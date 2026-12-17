namespace MediaControl;

internal static class SelfTest
{
    private sealed class Fake : IMediaSession
    {
        public string Called = "";
        public long Ticks;
        public TimeSpan Position = TimeSpan.FromSeconds(25), Min = TimeSpan.Zero, Max = TimeSpan.FromSeconds(30);
        private Task<bool> Hit(string name) { Called = name; return Task.FromResult(true); }
        public Task<bool> Play() => Hit("play"); public Task<bool> Pause() => Hit("pause");
        public Task<bool> Stop() => Hit("stop"); public Task<bool> Next() => Hit("next"); public Task<bool> Previous() => Hit("previous");
        public (TimeSpan position, TimeSpan min, TimeSpan max) Timeline() => (Position, Min, Max);
        public Task<bool> Seek(long ticks) { Ticks = ticks; return Hit("seek"); }
    }
    public static async Task Run()
    {
        var fake = new Fake();
        foreach (string action in new[] { "play", "pause", "stop", "next", "previous" })
            if (!await Program.Execute(fake, action) || fake.Called != action) throw new Exception("Bad action: " + action);
        if (!await Program.Execute(fake, "forward") || fake.Ticks != TimeSpan.FromSeconds(30).Ticks) throw new Exception("Forward clamp failed");
        if (!await Program.Execute(fake, "rewind") || fake.Ticks != TimeSpan.FromSeconds(15).Ticks) throw new Exception("Rewind failed");
        fake.Min = TimeSpan.FromSeconds(29);
        if (!await Program.Execute(fake, "rewind") || fake.Ticks != fake.Min.Ticks) throw new Exception("Rewind clamp failed");
        fake.Max = fake.Min;
        if (await Program.Execute(fake, "forward")) throw new Exception("Invalid timeline accepted");
        if (await Program.Execute(fake, "unknown")) throw new Exception("Unknown command accepted");
        Console.WriteLine("PASS: 7 actions, boundaries and invalid timeline");
    }
}
