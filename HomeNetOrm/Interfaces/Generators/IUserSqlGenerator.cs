using HomeNet.Models.Shared.Entity;
using HomeNetOrm.Models;

namespace HomeNetOrm.Interfaces.Generators
{
    internal interface IUserSqlGenerator : ISqlGenerator<UserEntity>
    {
        SqlQueryCommand GenerateSelectByEmail(string email);
        SqlQueryCommand GenerateEmailExists(string email);
        SqlQueryCommand GenerateSoftDelete(Guid id, string deletedName, DateTimeOffset updatedAt);
    }
}
