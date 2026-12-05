using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>The Credits page (Settings): the attributions the licences ask for. A credits file from the content pack replaces this text when there is one.</summary>
    public sealed partial class DriveGame
    {
        private const string BuiltInCredits = @"# Credits

## Maps
Map data © OpenStreetMap contributors, available under the Open Database Licence (ODbL). openstreetmap.org/copyright

## Highway Code
The rules taught here come from the Highway Code. It contains public sector information licensed under the Open Government Licence v3.0.

## Coach voice
The coach voice is generated with Piper (MIT licence) using the en_GB-cori-medium voice (CC BY 4.0). The voice was trained on the Hi-Fi TTS dataset (NVIDIA, OpenSLR 109), made from LibriVox recordings read by Cori Samuel.

## Sounds
Engine, indicator and road sounds are CC0 recordings from freesound.org by seth-m, GiocoSound, j1987 and others. Some engine loops were supplied by the owner.

## About this game
L to Local is a learning game. It is not an official test and is not made by the DVSA or DVLA. Always follow the current Highway Code on the road.";

        private void OpenCredits()
        {
            string fromPack = ResourceText("Content/credits");
            OpenTextPage(Ui.Get("credits.credits", "Credits"), fromPack.Length > 0 ? fromPack : BuiltInCredits, Mode.Settings);
        }
    }
}
