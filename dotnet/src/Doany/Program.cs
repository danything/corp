using Doany;

var app = await App.Build(Settings.FromEnvironment(Environment.GetEnvironmentVariable));
await app.RunAsync();
