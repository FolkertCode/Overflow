var builder = DistributedApplication.CreateBuilder(args);

var keycloak = builder.AddKeycloak("keycloak", 6001)
    .WithDataVolume("keycloak-data");

var questionService = builder.AddDotnetProject("question-service", "../QuestionService/QuestionService.csproj")
    .WithReference(keycloak)
    .WaitFor(keycloak);

builder.Build().Run();
