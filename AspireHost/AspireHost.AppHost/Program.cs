var builder = DistributedApplication.CreateBuilder(args);


//***************** Database configuration section *************************
// This section configures the databases used by the application.

// ****** Configure SQL Server ******
var sqlPassword = builder.AddParameter("sql-password", secret: true);

var sqlServer = builder.AddSqlServer("sql", sqlPassword, 50055)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDataVolume();

// ****** Configure Postgres Server ******
var authDb = sqlServer.AddDatabase("authDb");

var postgres = builder.AddPostgres("postgres")
                      .WithPgWeb();

var userprofiledb = postgres.AddDatabase("userprofiledb");

// ****** Configure Mongodb Server ******
var mongo = builder.AddMongoDB("mongo")
                   .WithLifetime(ContainerLifetime.Persistent);

var userpostdb = mongo.AddDatabase("userpostdb");

// ****** Configure Redis Server ******



// Add projects to the application
builder.AddProject<Projects.ApiGateway_Yarp>("apigateway-yarp");

builder.AddProject<Projects.AuthService_API>("authservice-api")
    .WithReference(authDb)
    .WaitFor(authDb);

builder.AddProject<Projects.UserProfileService_API>("userprofileservice-api")
    .WithReference(userprofiledb)
       .WaitFor(userprofiledb);


builder.AddProject<Projects.PostService_API>("postservice-api")
    .WithReference(userpostdb)
       .WaitFor(userpostdb);


builder.AddProject<Projects.CharService_API>("charservice-api");


builder.Build().Run();
