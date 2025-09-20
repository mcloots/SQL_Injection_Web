using Microsoft.Data.SqlClient;

namespace SQL_Injection_Web.Data
{
    public class DatabaseInitializer
    {
        private readonly IConfiguration _cfg;
        public DatabaseInitializer(IConfiguration cfg) => _cfg = cfg;

        public void EnsureDatabase()
        {
            var cs = _cfg.GetConnectionString("DefaultConnection");
            var builder = new SqlConnectionStringBuilder(cs);
            var dbName = builder.InitialCatalog ?? "VulnerableMvcDb";
            // Connect to master to create DB if missing
            var masterCs = new SqlConnectionStringBuilder(cs) { InitialCatalog = "master" }.ToString();

            using (var masterConn = new SqlConnection(masterCs))
            {
                masterConn.Open();
                using var cmd = masterConn.CreateCommand();
                cmd.CommandText = $"IF DB_ID(N'{dbName}') IS NULL CREATE DATABASE [{dbName}];";
                cmd.ExecuteNonQuery();
            }

            using (var conn = new SqlConnection(cs))
            {
                conn.Open();
                using var cmd = conn.CreateCommand();

                // Tabellen: users (met role) en instruments (met is_admin_only)
                cmd.CommandText = @"
IF OBJECT_ID(N'dbo.users','U') IS NULL
BEGIN
 CREATE TABLE dbo.users (
   id INT IDENTITY(1,1) PRIMARY KEY,
   username NVARCHAR(100) NOT NULL,
   password NVARCHAR(100) NOT NULL,
   role NVARCHAR(50) NOT NULL DEFAULT('user')
 );
END

IF OBJECT_ID(N'dbo.instruments','U') IS NULL
BEGIN
 CREATE TABLE dbo.instruments (
   id INT IDENTITY(1,1) PRIMARY KEY,
   name NVARCHAR(200) NOT NULL,
   category NVARCHAR(100) NOT NULL,
   brand NVARCHAR(100) NULL,
   is_admin_only BIT NOT NULL DEFAULT(0)
 );
END
";
                cmd.ExecuteNonQuery();

                // Seed data: users inclusief admin, en instruments (inclusief admin-only)
                cmd.CommandText = @"
IF NOT EXISTS (SELECT 1 FROM dbo.users)
BEGIN
 INSERT INTO dbo.users (username, password, role) VALUES ('alice','alicepass','user');
 INSERT INTO dbo.users (username, password, role) VALUES ('bob','bobpass','user');
 INSERT INTO dbo.users (username, password, role) VALUES ('admin','wowyouhackedme','admin');
END

IF NOT EXISTS (SELECT 1 FROM dbo.instruments)
BEGIN
 INSERT INTO dbo.instruments (name, category, brand, is_admin_only) VALUES ('Acoustic Guitar','Strings','Yamaha', 0);
 INSERT INTO dbo.instruments (name, category, brand, is_admin_only) VALUES ('Electric Guitar','Strings','Fender', 0);
 INSERT INTO dbo.instruments (name, category, brand, is_admin_only) VALUES ('Violin','Strings','Stentor', 0);
 INSERT INTO dbo.instruments (name, category, brand, is_admin_only) VALUES ('Flute','Wind','Yamaha', 0);
 INSERT INTO dbo.instruments (name, category, brand, is_admin_only) VALUES ('Saxophone','Wind','Selmer', 0);
 INSERT INTO dbo.instruments (name, category, brand, is_admin_only) VALUES ('Drum Kit','Percussion','Pearl', 0);
 INSERT INTO dbo.instruments (name, category, brand, is_admin_only) VALUES ('Cajon','Percussion','Meinl', 0);

 -- Admin-only / geheimere items voor demo (alleen zichtbaar voor admin)
 INSERT INTO dbo.instruments (name, category, brand, is_admin_only) VALUES ('Prototype Synth','Electronic','Acme Labs', 1);
 INSERT INTO dbo.instruments (name, category, brand, is_admin_only) VALUES ('Artist Prototype Harpsichord','Strings','Custom', 1);
 INSERT INTO dbo.instruments (name, category, brand, is_admin_only) VALUES ('Confidential Recorder','Wind','PrototypeCo', 1);
END
";
                cmd.ExecuteNonQuery();
            }

            Console.WriteLine($"Database ensured: {dbName}");
        }
    }
}
