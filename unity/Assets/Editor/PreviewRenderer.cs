#nullable enable
using System.IO;
using LToLocal.Game;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LToLocal.EditorTools
{
    /// <summary>Renders camera previews to PNG without a device, for quick visual checks:
    /// Unity -batchmode -projectPath unity -executeMethod LToLocal.EditorTools.PreviewRenderer.RenderViews -quit</summary>
    public static class PreviewRenderer
    {
        /// <summary>Chase and top-down views at each city scene's free-drive start, to check the lane layout and markings:
        /// Unity -batchmode -projectPath unity -executeMethod LToLocal.EditorTools.PreviewRenderer.RenderCityStarts -quit (needs graphics, so no -nographics)</summary>
        public static void RenderCityStarts()
        {
            Directory.CreateDirectory("Builds/Previews");
            var scenes = new (string path, string name)[]
            {
                (ProjectSetup.WolverhamptonScene, "wolverhampton"), (ProjectSetup.RingRoadScene, "ringroad"),
                (ProjectSetup.CoventryScene, "coventry"), (ProjectSetup.MotorwayScene, "m54"), (ProjectSetup.QueslettScene, "queslett"),
            };
            foreach (var (path, name) in scenes)
            {
                EditorSceneManager.OpenScene(path);
                var game = Object.FindAnyObjectByType<DriveGame>();
                if (game == null) continue;
                var cam = game.chaseCamera;
                Save(cam, "Builds/Previews/_warmup.png");
                var car = game.car;
                cam.fieldOfView = 60f;
                cam.nearClipPlane = 0.3f;
                cam.transform.SetPositionAndRotation(car.TransformPoint(new Vector3(0, 3.2f, -7.5f)), car.rotation * Quaternion.Euler(12, 0, 0));
                Save(cam, $"Builds/Previews/start_{name}_chase.png");
                cam.transform.SetPositionAndRotation(car.position + new Vector3(0, 38, 0), Quaternion.Euler(90, car.eulerAngles.y, 0));
                Save(cam, $"Builds/Previews/start_{name}_top.png");
                car.position += car.forward * 40f;
                cam.transform.SetPositionAndRotation(car.position + new Vector3(0, 38, 0), Quaternion.Euler(90, car.eulerAngles.y, 0));
                Save(cam, $"Builds/Previews/start_{name}_top_ahead.png");
            }
            Debug.Log("[LToLocal] City start previews written.");
        }

        /// <summary>Close-up views of the player's car from several sides (needs graphics, so no -nographics):
        /// Unity -batchmode -projectPath unity -executeMethod LToLocal.EditorTools.PreviewRenderer.RenderCar -quit</summary>
        public static void RenderCar()
        {
            Directory.CreateDirectory("Builds/Previews");
            EditorSceneManager.OpenScene(ProjectSetup.TownScene);
            var game = Object.FindAnyObjectByType<DriveGame>();
            if (game == null) return;
            var cam = game.chaseCamera; var car = game.car;
            cam.fieldOfView = 35f; cam.nearClipPlane = 0.1f;
            Save(cam, "Builds/Previews/_warmup.png");
            var views = new (string name, Vector3 offset)[]
            {
                ("front34", new Vector3(-4.2f, 1.7f, 5.2f)), ("side", new Vector3(-6.5f, 1.0f, 0f)), ("rear34", new Vector3(4.2f, 1.7f, -5.2f)),
                ("front", new Vector3(0f, 1.1f, 7f)), ("rear", new Vector3(0f, 1.2f, -7f)), ("top", new Vector3(0f, 7f, 0.1f)),
            };
            foreach (var (name, off) in views)
            {
                cam.transform.position = car.TransformPoint(off);
                cam.transform.rotation = Quaternion.LookRotation(car.TransformPoint(new Vector3(0, 0.75f, 0)) - cam.transform.position);
                Save(cam, $"Builds/Previews/car_{name}.png");
            }
            Debug.Log("[LToLocal] Car previews written.");
        }

        /// <summary>Views of one lane taper in the Coventry scene:
        /// Unity -batchmode -projectPath unity -executeMethod LToLocal.EditorTools.PreviewRenderer.RenderTaper -quit</summary>
        public static void RenderTaper()
        {
            Directory.CreateDirectory("Builds/Previews");
            EditorSceneManager.OpenScene(ProjectSetup.CoventryScene);
            var game = Object.FindAnyObjectByType<DriveGame>();
            var cam = game.chaseCamera;
            Save(cam, "Builds/Previews/_warmup.png");
            cam.fieldOfView = 60f;
            cam.nearClipPlane = 0.3f;
            var node = new Vector3(627.8f, 0f, -433.6f); // a Coventry lane drop, drawn from here towards (645.5, -463.6)
            float heading = 149.5f; // travel direction at the node
            var fwd = Quaternion.Euler(0, heading, 0) * Vector3.forward;
            cam.transform.SetPositionAndRotation(node + fwd * 17f + new Vector3(0, 45, 0), Quaternion.Euler(90, heading, 0));
            Save(cam, "Builds/Previews/taper_top.png");
            cam.transform.SetPositionAndRotation(node - fwd * 55f + new Vector3(0, 5.5f, 0), Quaternion.Euler(8, heading, 0));
            Save(cam, "Builds/Previews/taper_driver.png");
            Debug.Log("[LToLocal] Taper previews written.");
        }

        /// <summary>The Queslett roundabout from one approach, to check the signs and chevron boards:
        /// Unity -batchmode -projectPath unity -executeMethod LToLocal.EditorTools.PreviewRenderer.RenderQueslettApproach -quit</summary>
        public static void RenderQueslettApproach()
        {
            Directory.CreateDirectory("Builds/Previews");
            EditorSceneManager.OpenScene(ProjectSetup.QueslettScene);
            var game = Object.FindAnyObjectByType<DriveGame>();
            var cam = game.chaseCamera;
            Save(cam, "Builds/Previews/_warmup.png");
            cam.fieldOfView = 60f;
            cam.nearClipPlane = 0.3f;
            var sign = new Vector3(-39.589f, 0f, -27.489f); // the first approach sign (rs_1_1), drivers heading 17.5 degrees
            float heading = 17.47f;
            var fwd = Quaternion.Euler(0, heading, 0) * Vector3.forward;
            cam.transform.SetPositionAndRotation(sign - fwd * 28f + Vector3.up * 3.2f, Quaternion.Euler(8, heading, 0));
            Save(cam, "Builds/Previews/queslett_approach.png");
            cam.transform.SetPositionAndRotation(new Vector3(0, 70, -15), Quaternion.Euler(90, 0, 0));
            Save(cam, "Builds/Previews/queslett_top.png");
        }

        /// <summary>
        /// Renders the 3D store screenshots listed in content/store/screenshots.json (the shots whose screen is "drive") from the given map,
        /// position, heading and height, looking ahead and a little down, into Builds/StoreShots/&lt;id&gt;.png (the shots of menus need the
        /// app on a phone). Needs graphics, so run without -nographics:
        /// Unity -batchmode -projectPath unity -executeMethod LToLocal.EditorTools.PreviewRenderer.RenderStoreShots -quit
        /// </summary>
        public static void RenderStoreShots()
        {
            Directory.CreateDirectory("Builds/StoreShots");
            var root = LToLocal.Sim.MiniJson.Obj(LToLocal.Sim.MiniJson.Parse(File.ReadAllText("../content/store/screenshots.json")));
            string SceneFor(string map) => map switch
            {
                "wolverhampton" => ProjectSetup.WolverhamptonScene, "wolverhampton-test-area" => ProjectSetup.TestAreaScene,
                "m54-j2" => ProjectSetup.MotorwayScene, "suburb_practice" => ProjectSetup.SuburbScene, "rural_practice" => ProjectSetup.RuralScene,
                "ring_road_practice" => ProjectSetup.RingRoadScene, "coventry" => ProjectSetup.CoventryScene, "queslett_roundabout" => ProjectSetup.QueslettScene,
                _ => "",
            };
            string openScene = "";
            DriveGame? game = null;
            foreach (var o in LToLocal.Sim.MiniJson.Arr(root["shots"]))
            {
                var s = LToLocal.Sim.MiniJson.Obj(o);
                if ((s["screen"] as string) != "drive") continue;
                string scene = SceneFor(s["map"] as string ?? "");
                if (scene.Length == 0) continue;
                if (scene != openScene)
                {
                    EditorSceneManager.OpenScene(scene);
                    openScene = scene;
                    game = Object.FindAnyObjectByType<DriveGame>();
                    Save(game!.chaseCamera, "Builds/StoreShots/_warmup.png");
                }
                var cam = game!.chaseCamera;
                cam.fieldOfView = 60f;
                cam.nearClipPlane = 0.3f;
                float heading = (float)LToLocal.Sim.MiniJson.Num(s["headingDeg"]);
                var at = new Vector3((float)LToLocal.Sim.MiniJson.Num(s["x"]), (float)LToLocal.Sim.MiniJson.Num(s["height"]), (float)LToLocal.Sim.MiniJson.Num(s["z"]));
                string id = s["id"] as string ?? "";
                // Aim at the real subject when the listed position misses it: the first roundabout of the map, or the first school sign.
                string cityDir = "../content/cities/" + (s["map"] as string) + "/";
                if (id.Contains("roundabout") && File.Exists(cityDir + "roundabout_lanes.json"))
                {
                    var rl = LToLocal.Sim.MiniJson.Arr(LToLocal.Sim.MiniJson.Obj(LToLocal.Sim.MiniJson.Parse(File.ReadAllText(cityDir + "roundabout_lanes.json")))["roundabouts"]);
                    if (rl.Count > 0)
                    {
                        var r0 = LToLocal.Sim.MiniJson.Obj(rl[0]);
                        var centre = new Vector3((float)LToLocal.Sim.MiniJson.Num(r0["centerX"]), 0, (float)LToLocal.Sim.MiniJson.Num(r0["centerZ"]));
                        at = centre - Quaternion.Euler(0, heading, 0) * Vector3.forward * 38f + Vector3.up * (float)LToLocal.Sim.MiniJson.Num(s["height"]);
                    }
                }
                else if (id.Contains("school") && File.Exists(cityDir + "warning_signs.json"))
                {
                    foreach (var w in LToLocal.Sim.MiniJson.Arr(LToLocal.Sim.MiniJson.Obj(LToLocal.Sim.MiniJson.Parse(File.ReadAllText(cityDir + "warning_signs.json")))["warningSigns"]))
                    {
                        var wo = LToLocal.Sim.MiniJson.Obj(w);
                        if ((wo["kind"] as string) != "school") continue;
                        heading = (float)LToLocal.Sim.MiniJson.Num(wo["heading"]);
                        var sign = new Vector3((float)LToLocal.Sim.MiniJson.Num(wo["x"]), 0, (float)LToLocal.Sim.MiniJson.Num(wo["z"]));
                        at = sign - Quaternion.Euler(0, heading, 0) * Vector3.forward * 34f + Quaternion.Euler(0, heading + 90f, 0) * Vector3.forward * 3f + Vector3.up * 3.5f; // a driver coming up to the sign, a little to the side to clear the roadside trees // back and up from the sign, clear of trees
                        break;
                    }
                }
                cam.transform.SetPositionAndRotation(at, Quaternion.Euler(id.Contains("school") ? 6f : 28f, heading, 0));
                Save(cam, $"Builds/StoreShots/{s["id"]}.png");
            }
            Debug.Log("[LToLocal] Store screenshots written to Builds/StoreShots.");
        }

        /// <summary>One view for checking a detail: -shot "&lt;scene name&gt; x z headingDeg height pitchDeg file.png" on the command line.</summary>
        public static void RenderAt()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-shot");
            var p = args[i + 1].Split(' ');
            EditorSceneManager.OpenScene($"Assets/Scenes/{p[0]}.unity");
            var game = Object.FindAnyObjectByType<DriveGame>();
            var cam = game.chaseCamera;
            cam.fieldOfView = 60f;
            cam.transform.SetPositionAndRotation(new Vector3(float.Parse(p[1]), float.Parse(p[4]), float.Parse(p[2])), Quaternion.Euler(float.Parse(p[5]), float.Parse(p[3]), 0));
            Directory.CreateDirectory("Builds/StoreShots");
            Save(cam, "Builds/StoreShots/" + p[6]);
            Save(cam, "Builds/StoreShots/" + p[6]);
        }

        public static void RenderViews()
        {
            Directory.CreateDirectory("Builds/Previews");

            // Roundabout: aerial view and the driver's view from the start position
            EditorSceneManager.OpenScene(ProjectSetup.RoundaboutScene);
            var game = Object.FindAnyObjectByType<DriveGame>();
            var cam = game.chaseCamera;
            Save(cam, "Builds/Previews/_warmup.png"); // first render after load can miss shaders

            cam.fieldOfView = 60f;
            cam.transform.SetPositionAndRotation(new Vector3(0, 110, -25), Quaternion.Euler(80, 0, 0));
            Save(cam, "Builds/Previews/roundabout_aerial.png");

            var car = game.car;
            cam.transform.SetPositionAndRotation(car.TransformPoint(new Vector3(0, 3.2f, -7.5f)), car.rotation * Quaternion.Euler(12, 0, 0));
            Save(cam, "Builds/Previews/roundabout_chase.png");

            // Move the car close to the give-way line and look from the driver's seat
            car.position += car.forward * 95f;
            cam.fieldOfView = game.cockpitFov;
            cam.nearClipPlane = 0.05f;
            cam.transform.SetPositionAndRotation(car.TransformPoint(game.cockpitOffset), car.rotation * Quaternion.Euler(game.cockpitPitch, 0f, 0f));
            Save(cam, "Builds/Previews/roundabout_seat.png");

            // Two-lane roundabout: aerial, close-up of markings, and the driver's view on the approach
            EditorSceneManager.OpenScene(ProjectSetup.TwoLaneRoundaboutScene);
            game = Object.FindAnyObjectByType<DriveGame>();
            cam = game.chaseCamera;
            Save(cam, "Builds/Previews/_warmup.png");
            cam.fieldOfView = 60f;
            cam.nearClipPlane = 0.3f;
            cam.transform.SetPositionAndRotation(new Vector3(0, 75, -20), Quaternion.Euler(78, 0, 0));
            Save(cam, "Builds/Previews/twolane_aerial.png");
            cam.transform.SetPositionAndRotation(new Vector3(3, 22, -55), Quaternion.Euler(55, 0, 0));
            Save(cam, "Builds/Previews/twolane_approach_markings.png");
            car = game.car;
            car.position += car.forward * 90f;
            cam.fieldOfView = game.cockpitFov;
            cam.nearClipPlane = 0.05f;
            cam.transform.SetPositionAndRotation(car.TransformPoint(game.cockpitOffset), car.rotation * Quaternion.Euler(game.cockpitPitch, 0f, 0f));
            Save(cam, "Builds/Previews/twolane_seat.png");

            // Town: crossroads from above, the zebra, the driver's view at the lights and at the Mill Lane give-way line
            EditorSceneManager.OpenScene(ProjectSetup.TownScene);
            game = Object.FindAnyObjectByType<DriveGame>();
            cam = game.chaseCamera;
            Save(cam, "Builds/Previews/_warmup.png");
            cam.fieldOfView = 60f;
            cam.nearClipPlane = 0.3f;
            cam.transform.SetPositionAndRotation(new Vector3(-8, 38, -30), Quaternion.Euler(55, 15, 0));
            Save(cam, "Builds/Previews/town_crossroads.png");
            cam.transform.SetPositionAndRotation(new Vector3(52, 5, -1.75f), Quaternion.Euler(14, 90, 0));
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (t.name == "BelishaOn" || (t.name == "On" && t.parent != null && t.parent.name == "Red")) t.gameObject.SetActive(true);
            Save(cam, "Builds/Previews/town_zebra.png");
            cam.transform.SetPositionAndRotation(new Vector3(-22, 1.6f, 1.75f), Quaternion.Euler(4, 90, 0));
            cam.fieldOfView = 40f;
            Save(cam, "Builds/Previews/town_signal_closeup.png");
            cam.fieldOfView = 60f;
            cam.transform.SetPositionAndRotation(new Vector3(-60, 160, -60), Quaternion.Euler(90, 0, 0));
            Save(cam, "Builds/Previews/town_aerial.png");
            cam.transform.SetPositionAndRotation(new Vector3(-64, 2.2f, 1.75f), Quaternion.Euler(3, 90, 0));
            cam.fieldOfView = 45f;
            Save(cam, "Builds/Previews/town_direction_sign.png");
            cam.transform.SetPositionAndRotation(new Vector3(-100, 3f, -118.25f), Quaternion.Euler(6, 90, 0));
            Save(cam, "Builds/Previews/town_school.png");
            cam.fieldOfView = 60f;
            var town = new LToLocal.Sim.TownGeometry();
            car = game.car;
            foreach (var (anchor, name) in new[] { ("crossroads_signals", "town_seat_lights"), ("tjunction_north", "town_seat_giveway"), ("school_street", "town_seat_school") })
            {
                var (p, h) = town.AnchorPose(anchor);
                var (seg, s0) = town.Anchors[anchor];
                var lane = town.Graph.Segments[seg];
                (p, h) = lane.Path.Sample(System.Math.Min(lane.Length - 4, s0 + (anchor == "school_street" ? 0 : 42)));
                car.SetPositionAndRotation(new Vector3((float)p.X, 0, (float)p.Z), Quaternion.Euler(0, (float)(h * Mathf.Rad2Deg), 0));
                cam.fieldOfView = game.cockpitFov;
                cam.nearClipPlane = 0.05f;
                cam.transform.SetPositionAndRotation(car.TransformPoint(game.cockpitOffset), car.rotation * Quaternion.Euler(game.cockpitPitch, 0f, 0f));
                Save(cam, $"Builds/Previews/{name}.png");
            }

            // Wolverhampton (beta): from above, and the driver's view at the start of the mock-test route
            EditorSceneManager.OpenScene(ProjectSetup.WolverhamptonScene);
            game = Object.FindAnyObjectByType<DriveGame>();
            cam = game.chaseCamera;
            Save(cam, "Builds/Previews/_warmup.png");
            cam.fieldOfView = 60f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 2000f;
            RenderSettings.fog = false;
            cam.transform.SetPositionAndRotation(new Vector3(0, 900, 30), Quaternion.Euler(90, 0, 0));
            Save(cam, "Builds/Previews/wolverhampton_aerial.png");
            car = game.car;
            cam.transform.SetPositionAndRotation(car.position + new Vector3(0, 60, 0) - car.forward * 60, Quaternion.LookRotation(car.forward * 60 + Vector3.down * 60));
            Save(cam, "Builds/Previews/wolverhampton_start_oblique.png");
            // The busiest junction, close up
            var built = new LToLocal.Sim.RoadPackGraph(LToLocal.Sim.RoadPack.Parse(System.IO.File.ReadAllText("../content/cities/wolverhampton/roadpack.json")));
            var counts = new System.Collections.Generic.Dictionary<int, int>();
            foreach (var sg in built.Graph.Segments) if (sg.Kind == LToLocal.Sim.SegmentKind.Connector) counts[sg.Node] = counts.TryGetValue(sg.Node, out var cn) ? cn + 1 : 1;
            int busiest = 0, most = 0;
            foreach (var kv in counts) if (kv.Value > most) { most = kv.Value; busiest = kv.Key; }
            var bc = built.Graph.Nodes[busiest].Centre;
            cam.transform.SetPositionAndRotation(new Vector3((float)bc.X, 45, (float)bc.Z - 40), Quaternion.Euler(48, 0, 0));
            Save(cam, "Builds/Previews/wolverhampton_junction.png");
            // A second, ordinary junction near the start
            cam.transform.SetPositionAndRotation(car.position + Vector3.up * 30 - car.forward * 5, Quaternion.LookRotation(car.forward * 40 + Vector3.down * 30));
            Save(cam, "Builds/Previews/wolverhampton_ahead.png");
            // A placed direction sign, seen by a driver 22 m before it
            var signDoc = LToLocal.Sim.MiniJson.Obj(LToLocal.Sim.MiniJson.Parse(System.IO.File.ReadAllText("../content/cities/wolverhampton/direction_signs.json")));
            var sign0 = LToLocal.Sim.MiniJson.Obj(LToLocal.Sim.MiniJson.Arr(signDoc["signs"])[0]);
            float sh = (float)LToLocal.Sim.MiniJson.Num(sign0["heading"]);
            var signPos = new Vector3((float)LToLocal.Sim.MiniJson.Num(sign0["x"]), 0, (float)LToLocal.Sim.MiniJson.Num(sign0["z"]));
            var back = Quaternion.Euler(0, sh, 0) * Vector3.forward;
            var right = Quaternion.Euler(0, sh + 90, 0) * Vector3.forward;
            cam.fieldOfView = 50f;
            cam.transform.SetPositionAndRotation(signPos - back * 22 + right * 3.5f + Vector3.up * 1.4f, Quaternion.LookRotation(signPos + Vector3.up * 2.3f - (signPos - back * 22 + right * 3.5f + Vector3.up * 1.4f)));
            Save(cam, "Builds/Previews/wolverhampton_sign.png");
            RenderSettings.fog = true;
            cam.fieldOfView = game.cockpitFov;
            cam.nearClipPlane = 0.05f;
            cam.transform.SetPositionAndRotation(car.TransformPoint(game.cockpitOffset), car.rotation * Quaternion.Euler(game.cockpitPitch, 0f, 0f));
            Save(cam, "Builds/Previews/wolverhampton_seat.png");

            Debug.Log("[LToLocal] Previews rendered.");
        }

        private static void Save(Camera cam, string path)
        {
            var rt = new RenderTexture(1600, 727, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            cam.targetTexture = null;
            RenderTexture.active = null;
        }
    }
}
