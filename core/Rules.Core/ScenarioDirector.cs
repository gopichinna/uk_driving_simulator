using System;
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// What a course can do for a scenario. Names are the scenario.v0 vocabulary: anchors (e.g. "zebra"),
    /// crossings ("zebra", "mill_lane_mouth", "church_st_mouth") and junctions ("tjunction_north", "tjunction_south").
    /// Courses do what they support and ignore the rest.
    /// </summary>
    public interface IScenarioWorld
    {
        /// <summary>Where a named anchor, crossing or junction is.</summary>
        bool TryLocate(string name, out Vec2 position, out double heading);
        void SetTrafficDensity(double value01);
        void PedestrianWaits(string crossing);
        void PedestrianStepsOut(string crossing);
        void CarEmerges(string junction, double gapS, in CarState player);
        void ParkedCar(string anchor, double offsetM);
        void CyclistAhead(string anchor, double offsetM, double speedMph);
        /// <summary>Turns the lights facing the player amber now; false if there are none ahead.</summary>
        bool LightsTurnAmber(in CarState player);
        /// <summary>Roundabouts: 0 while still on it or approaching, else the exit number the player left by.</summary>
        int ExitTaken(in CarState player);

        // Motorways (scenario.v0 R16 events). Courses without motorways keep the defaults.
        /// <summary>The next gantry ahead shows a red X over a lane (0 = left). False if there's no gantry ahead.</summary>
        bool RedX(int lane, in CarState player) => false;
        /// <summary>The next gantry ahead shows a lower limit in a red ring.</summary>
        bool VariableLimit(int mph, in CarState player) => false;
        /// <summary>A slower vehicle appears ahead in a lane (0 = left).</summary>
        void SlowVehicleAhead(int lane, double speedMph, double offsetM, in CarState player) { }
        /// <summary>Is the car stopped somewhere safe after a breakdown (hard shoulder or emergency area)?</summary>
        bool SafeStopPlace(in CarState player) => false;
    }

    /// <summary>
    /// Plays one scripted scenario: sets it up, fires each event when the player comes within its distance, and
    /// decides when it is over (finish point reached, the right exit taken, time driven, or time up).
    /// Engine-free and deterministic; the course does the actual spawning.
    /// </summary>
    public sealed class ScenarioDirector
    {
        private readonly ScenarioDef _def;
        private readonly bool[] _fired;
        private double _elapsed, _travelled;
        private Vec2 _startPos, _lastPos;

        public ScenarioDirector(ScenarioDef def)
        {
            _def = def;
            _fired = new bool[def.Events.Count];
        }

        public ScenarioDef Definition => _def;
        public bool Finished { get; private set; }
        /// <summary>True if the drive ends by itself at a marked finish point (so the learner must drive there; no early "Done").</summary>
        public bool HasFinishPoint => _def.Events.Exists(e => e.Type == "finish_at");
        public bool Completed { get; private set; }
        public string Note { get; private set; } = "";
        public double Elapsed => _elapsed;
        public double TimeLeft => Math.Max(0, (IsIndependentDriving ? IndependentMinutes * 60 : _def.LimitSeconds) - _elapsed);
        /// <summary>The drive ends at a place (finish point or exit), not when the clock runs out, so the clock is only a safety net.</summary>
        public bool EndsAtPlace => !IsIndependentDriving && _def.EndsAtPlace;
        /// <summary>The exit the player is asked to take (0 if none).</summary>
        public int RequiredExit { get; private set; }
        /// <summary>Independent driving (the mock test): minutes to drive, "satnav" | "signs" | "mixed", and the instruction shown.</summary>
        public double IndependentMinutes { get; private set; }
        public string IndependentMode { get; private set; } = "";
        public string IndependentInstruction { get; private set; } = "";
        /// <summary>"Follow the signs" destination (a POI id the course can locate), or empty.</summary>
        public string IndependentDestination { get; private set; } = "";
        public bool IsIndependentDriving => IndependentMinutes > 0;
        /// <summary>Driving conditions for the scenario (scenario.v0 "conditions"): "day" | "dusk" | "night", "clear" | "rain" | "fog".</summary>
        public string TimeOfDay { get; private set; } = "day";
        public string Weather { get; private set; } = "clear";
        public double VisibilityM { get; private set; } = 1000;
        /// <summary>The car has lost power (breakdown event): the player should coast to a safe place and stop.</summary>
        public bool BrokenDown { get; private set; }
        private double _breakdownAtM = double.NaN, _brokeDownAt;

        /// <summary>Lines the examiner says (keys in virtual_test/examiner.json), queued by "examiner" events; the game plays them and calls <see cref="TakeExaminerLine"/>.</summary>
        private readonly Queue<string> _examinerSays = new Queue<string>();
        public string? TakeExaminerLine() => _examinerSays.Count > 0 ? _examinerSays.Dequeue() : null;
        private bool _emergencyStop;
        /// <summary>True once, when the examiner gives the "stop" signal of an emergency stop event.</summary>
        public bool TakeEmergencyStop() { bool b = _emergencyStop; _emergencyStop = false; return b; }

        public void Start(IScenarioWorld world, in CarState player)
        {
            _startPos = _lastPos = new Vec2(player.X, player.Z);
            for (int i = 0; i < _def.Events.Count; i++)
            {
                var e = _def.Events[i];
                switch (e.Type)
                {
                    case "traffic_density": world.SetTrafficDensity(e.Num("value", 0.5)); _fired[i] = true; break;
                    case "parked_car": world.ParkedCar(e.Str("anchor"), ClearOfStart(world, e.Str("anchor"), e.Num("offsetM"))); _fired[i] = true; break;
                    case "cyclist_ahead": world.CyclistAhead(e.Str("anchor"), ClearOfStart(world, e.Str("anchor"), e.Num("offsetM", 40)), e.Num("speedMph", 12)); _fired[i] = true; break;
                    case "take_exit": RequiredExit = (int)e.Num("exitNumber", 1); _fired[i] = true; break;
                    case "breakdown": _breakdownAtM = e.Num("atM", 200); _fired[i] = true; break;
                    case "slow_vehicle_ahead": world.SlowVehicleAhead((int)e.Num("lane"), e.Num("speedMph", 50), Math.Max(CrashCheckClearM, e.Num("offsetM", 120)), player); _fired[i] = true; break;
                    case "conditions":
                        TimeOfDay = e.Str("timeOfDay") is { Length: > 0 } tod ? tod : "day";
                        Weather = e.Str("weather") is { Length: > 0 } w ? w : "clear";
                        VisibilityM = e.Num("visibilityM", 1000);
                        _fired[i] = true;
                        break;
                    case "independent_driving":
                        IndependentMinutes = e.Num("minutes", 35);
                        IndependentMode = e.Str("mode");
                        IndependentInstruction = e.Str("instruction");
                        IndependentDestination = e.Str("poiId");
                        _fired[i] = true;
                        break;
                }
            }
        }

        public void Step(double dt, IScenarioWorld world, in CarState player)
        {
            if (Finished) return;
            _elapsed += dt;
            var p = new Vec2(player.X, player.Z);
            double step = (p - _lastPos).Length;
            if (step < 3.0) _travelled += step;   // a bigger jump in one step is the car being put at its start (a teleport), not driving
            _lastPos = p;

            for (int i = 0; i < _def.Events.Count; i++)
            {
                var e = _def.Events[i];
                switch (e.Type)
                {
                    case "pedestrian_waits":
                        if (!_fired[i] && Within(world, e.Str("crossing"), p, e.Num("whenPlayerWithinM", 50))) { world.PedestrianWaits(e.Str("crossing")); _fired[i] = true; }
                        break;
                    case "pedestrian_steps_out":
                        if (!_fired[i] && Within(world, e.Str("crossing"), p, e.Num("whenPlayerWithinM", 30))) { world.PedestrianStepsOut(e.Str("crossing")); _fired[i] = true; }
                        break;
                    case "car_emerges":
                        if (!_fired[i] && Within(world, e.Str("junction"), p, e.Num("whenPlayerWithinM", 40))) { world.CarEmerges(e.Str("junction"), e.Num("gapS", 4), player); _fired[i] = true; }
                        break;
                    case "red_x":
                        if (!_fired[i] && _elapsed > 1 && world.RedX((int)e.Num("lane"), player)) _fired[i] = true;
                        break;
                    case "variable_limit":
                        if (!_fired[i] && _elapsed > 1 && world.VariableLimit((int)e.Num("mph", 50), player)) _fired[i] = true;
                        break;
                    case "lights_turn_amber":
                        if (!_fired[i] && Within(world, "crossroads_signals_line", p, e.Num("whenPlayerWithinM", 45)) && world.LightsTurnAmber(player)) _fired[i] = true;
                        break;
                    case "examiner":            // { "type": "examiner", "atS": 8, "key": "examiner.estop.brief" }
                        if (!_fired[i] && _elapsed >= e.Num("atS", 0)) { _examinerSays.Enqueue(e.Str("key")); _fired[i] = true; }
                        break;
                    case "emergency_stop":      // { "type": "emergency_stop", "atS": 14 }: the examiner says "Stop!"
                        if (!_fired[i] && _elapsed >= e.Num("atS", 10)) { _emergencyStop = true; _examinerSays.Enqueue("examiner.estop.signal"); _fired[i] = true; }
                        break;
                    case "finish_at":
                        if (world.TryLocate(e.Str("anchor"), out var a, out _) && _elapsed > 5)
                        {
                            double need = Math.Abs(e.Num("offsetM", 50));
                            double away = (p - a).Length;
                            // A real offset means "finish once this far from the anchor". A zero or tiny offset used to finish at once
                            // (any distance is >= 0), ending lesson 8 about 5 seconds in; read it as "arrive at the anchor" after a proper drive.
                            if (need < 20 ? (away <= 20 && _travelled >= 40) : (away >= need && _travelled >= need * 0.6)) Finish(true, "");
                        }
                        break;
                    case "finish_after_s":
                        if (!IsIndependentDriving && !WaitingForBreakdownStop && _elapsed >= e.Num("seconds", 90))
                        {
                            // Same rule as the time-limit safety net below: a car that never really moved has nothing to judge,
                            // so sitting still for the whole drive is not "well driven".
                            bool drove = _travelled >= 20;
                            Finish(drove, drove ? "" : "The car hardly moved, so there was nothing to judge. Try again and drive along the road.");
                        }
                        break;
                    case "take_exit":
                        int exit = world.ExitTaken(player);
                        if (exit > 0) Finish(true, exit == RequiredExit ? "" : $"You left by exit {exit}. The plan was exit {RequiredExit}.");
                        break;
                }
                if (Finished) return;
            }
            if (!double.IsNaN(_breakdownAtM) && !BrokenDown && _travelled >= _breakdownAtM) { BrokenDown = true; _brokeDownAt = _elapsed; }
            if (BrokenDown && _elapsed - _brokeDownAt > 2 && player.SpeedMps < 0.3)
            {
                bool safe = world.SafeStopPlace(player);
                Finish(safe, safe ? "You stopped safely off the live lanes."
                                  : "You stopped in a live lane. After a breakdown, get onto the hard shoulder or into an emergency area.");
                return;
            }
            if (IndependentDestination.Length > 0 && world.TryLocate(IndependentDestination, out var dest, out _) && (dest - p).Length < 35)
                Finish(true, "You reached the destination by following the signs.");
            if (Finished) return;
            double limit = IsIndependentDriving ? IndependentMinutes * 60 : _def.DurationS;   // the safety net; "finish after N seconds" ends the drive earlier (and waits out a breakdown)
            if (_elapsed >= limit)
            {
                // A drive where the car never really moved has nothing to judge: do not call it done (and "well driven") because the clock ran out.
                bool drove = IsIndependentDriving || _travelled >= 20;
                // A drive that ends at a marked finish point and ran out of time before reaching it is not passed.
                if (HasFinishPoint && !IsIndependentDriving) { Finish(false, "You ran out of time before the finish. Try again and keep moving."); return; }
                Finish(drove, IsIndependentDriving ? "" : drove ? "Time is up for this drive." : "The car hardly moved, so there was nothing to judge. Try again and drive along the road.");
            }
        }

        /// <summary>Breakdown scenarios don't end on the clock while the car is still rolling to a stop.</summary>
        private bool WaitingForBreakdownStop => BrokenDown;

        private void Finish(bool completed, string note)
        {
            Finished = true;
            Completed = completed;
            Note = note;
        }

        /// <summary>Roughly how far the player still has to go to the finish point, in metres, or null if this drive has no finish point or the world cannot place it. Mirrors the rule in <see cref="Step"/>.</summary>
        public double? DistanceToFinishM(IScenarioWorld world, in CarState player)
        {
            foreach (var e in _def.Events)
            {
                if (e.Type != "finish_at") continue;
                if (!world.TryLocate(e.Str("anchor"), out var a, out _)) return null;
                double need = Math.Abs(e.Num("offsetM", 50));
                double away = (new Vec2(player.X, player.Z) - a).Length;
                return need < 20 ? Math.Max(0, away - 20) : Math.Max(0, need - away);
            }
            return null;
        }

        private const double CrashCheckClearM = CrashCheck.StartClearM;

        /// <summary>
        /// Moves an offset (metres along the anchor's heading) forward until the actor it places is at least
        /// <see cref="CrashCheck.StartClearM"/> from where the player starts, so nothing appears on or beside the player's car.
        /// </summary>
        public double ClearOfStart(IScenarioWorld world, string anchor, double offsetM)
        {
            if (!world.TryLocate(anchor, out var pos, out double heading)) return offsetM;
            var dir = Vec2.FromHeading(heading);
            double off = offsetM;
            for (int i = 0; i < 200 && (pos + dir * off - _startPos).Length < CrashCheckClearM; i++) off += 1;
            return off;
        }

        private static bool Within(IScenarioWorld world, string name, Vec2 p, double m) =>
            world.TryLocate(name, out var pos, out _) && (pos - p).Length <= m;
    }
}
