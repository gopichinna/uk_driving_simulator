namespace LToLocal.Game
{
    /// <summary>Shared positions on the driving screen, so the mirrors, the scoreboard and the buttons stay in step.</summary>
    public static class HudLayout
    {
        /// <summary>Top of the three mirrors, as a fraction of the screen height: just under the top bar.</summary>
        public const float MirrorTop = 0.105f;
        /// <summary>Height of the top bar, as a fraction of the screen height.</summary>
        public const float TopBar = 0.085f;
        /// <summary>The door mirrors: width as a fraction of the screen width, margin from the screen edge, and width-to-height ratio. The rear-view mirror likewise.</summary>
        public const float SideW = 0.19f, SideMargin = 0.013f, SideAspect = 1.5f;   // bigger and taller than before, so the road beside and behind is easy to read
        public const float RearW = 0.26f, RearAspect = 3.8f;
    }
}
