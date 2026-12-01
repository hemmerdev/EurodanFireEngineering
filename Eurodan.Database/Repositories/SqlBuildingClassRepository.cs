using Eurodan.Core.Interfaces;
using Eurodan.Core.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Eurodan.Data.Repositories
{
    public class SqlBuildingClassRepository(string connectionString) : IReadOnlyRepository<BuildingClass>
    {
        private readonly string _connectionString = connectionString;

        public IEnumerable<BuildingClass> GetAll()
        {
            var buildingClasses = new List<BuildingClass>();
            string query = @"SELECT BuildingClassId, ClassCode, Description
                             FROM dbo.BUILDINGCLASS
                             ORDER BY BuildingClassId";

            using (SqlConnection connection = new(_connectionString))
            {
                using SqlCommand cmd = new(query, connection);
                connection.Open();

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    buildingClasses.Add(MapBuildingClass(reader));
                }
            }

            return buildingClasses;
        }

        public BuildingClass? GetById(int id)
        {
            BuildingClass? buildingClass = null;
            string query = @"SELECT BuildingClassId, ClassCode, Description
                             FROM dbo.BUILDINGCLASS
                             WHERE BuildingClassId = @BuildingClassId";

            using (SqlConnection connection = new(_connectionString))
            {
                using SqlCommand cmd = new(query, connection);
                cmd.Parameters.Add("@BuildingClassId", SqlDbType.Int).Value = id;
                connection.Open();

                using SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    buildingClass = MapBuildingClass(reader);
                }
            }

            return buildingClass;
        }

        private static BuildingClass MapBuildingClass(SqlDataReader reader)
        {
            return new BuildingClass
            {
                BuildingClassId = reader.GetInt32(reader.GetOrdinal("BuildingClassId")),
                ClassCode = reader.GetString(reader.GetOrdinal("ClassCode")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description"))
            };
        }
    }
}
