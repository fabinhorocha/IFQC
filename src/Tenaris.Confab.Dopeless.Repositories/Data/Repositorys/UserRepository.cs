using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Dopeless.Domain.Core.Interfaces.Repositorys;
using Tenaris.Confab.Dopeless.Domain.Models;

namespace Tenaris.Confab.Dopeless.Infrastructure.Repository.Data.Repositorys
{
    public class UserRepository : IUserRepository
    {
        private readonly IConfiguration configuration;

        public UserRepository(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public User CheckLogin(string identification, string password)
        {
            using (var conn = new SqlConnection(configuration.GetConnectionString("Level2")))
            {

                var lookup = new Dictionary<int, User>();


                conn.Query<User, Group, SRQUser, User>(@" 
                                       SELECT 
                                            U.idUser, 
                                            U.Identification, 
                                            U.[Password], 
                                            U.LastName, 
                                            U.FirstName, 
                                            G.idGroup, 
                                            G.idZone, 
                                            G.Name, 
                                            G.[Description],
                                            S.idUser,
                                            S.srqUser,
                                            S.srqPass
                                        FROM[SECURITY].secUser U
                                        INNER JOIN secSRQ S ON U.idUser = S.idUser
                                        JOIN[SECURITY].VWsecUserGroup UG ON UG.idUser = U.idUser
                                        JOIN[SECURITY].secGroup G ON G.idGroup = UG.idGroup
                                        WHERE U.Identification = @identification and U.[Password] = @password  and U.Active = 1 and UG.Active = 1 ",
                                (U, G, S) =>
                                {
                                    User userData;

                                    U.SrqUser = S;

                                    if (!lookup.TryGetValue(U.idUser, out userData))
                                    {
                                        lookup.Add(U.idUser, userData = U);
                                    }

                                    if (userData.Groups == null)
                                        userData.Groups = new List<Group>();

                                    userData.Groups.Add(G);

                                    return userData;
                                },
                                new { identification = identification, password = password },
                                 splitOn: "idUser,idGroup,idUser"
                ).AsQueryable();

                return lookup.Values.Cast<User>().SingleOrDefault();
            }
        }

        public User GetSrqUser(int idUserN2)
        {


            using (var conn = new SqlConnection(configuration.GetConnectionString("Level2")))
            {

                var lookup = new Dictionary<int, User>();


                conn.Query<User, Group, SRQUser, User>(@" 
                                       SELECT 
                                            U.idUser, 
                                            U.Identification, 
                                            U.[Password], 
                                            U.LastName, 
                                            U.FirstName, 
                                            G.idGroup, 
                                            G.idZone, 
                                            G.Name, 
                                            G.[Description],
                                            S.idUser,
                                            S.srqUser,
                                            S.srqPass
                                        FROM[SECURITY].secUser U
                                        INNER JOIN secSRQ S ON U.idUser = S.idUser
                                        INNER JOIN [SECURITY].VWsecUserGroup UG ON UG.idUser = U.idUser
                                        INNER JOIN [SECURITY].secGroup G ON G.idGroup = UG.idGroup
                                        WHERE U.idUser = @idUser and U.Active = 1 and UG.Active = 1 ",
                                (U, G, S) =>
                                {
                                    User userData;

                                    U.SrqUser = S;

                                    if (!lookup.TryGetValue(U.idUser, out userData))
                                    {
                                        lookup.Add(U.idUser, userData = U);
                                    }

                                    if (userData.Groups == null)
                                        userData.Groups = new List<Group>();

                                    userData.Groups.Add(G);


                                    return userData;
                                },
                                new { idUser = idUserN2 },
                                 splitOn: "idUser,idGroup,idUser"
                ).AsQueryable();

                return lookup.Values.Cast<User>().SingleOrDefault();
            }

        }

    }

}
