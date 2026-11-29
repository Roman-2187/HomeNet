using HomeNet.Infrastructure.Shared.Interfaces.Diagnostics;
using HomeNet.Models.Shared.Entity;
using HomeNetOrm.Interfaces.DbInfrastructure;
using HomeNetOrm.Interfaces.Generators;
using HomeNetOrm.Models;

namespace HomeNetOrm.Generators.Base
{
    // 🔥 Класс чист от репликации, занимается только доменной логикой пользователей
    internal class UserSqlGenerator(
        IEnumerable<TableSchema> schemas,
        ISqlDialectTranslator translator,
        ICastomLogger logger)
        : BaseSqlGenerator<UserEntity>(schemas, translator, logger), IUserSqlGenerator
    {
        public SqlQueryCommand GenerateSelectByEmail(string email) =>
            CreateQuery()
                .Emit(Select).Fields().Emit(From).Table()
                .Emit(Where).Col(u => u.Email).Emit(Equal).Param(u => u.Email, email)
                .Build();

        public SqlQueryCommand GenerateEmailExists(string email) =>
            CreateQuery()
                .Emit(Select).CountAll().Emit(From).Table()
                .Emit(Where).Col(u => u.Email).Emit(Equal).Param(u => u.Email, email)
                .Build();
        
        public SqlQueryCommand GenerateSoftDelete(Guid id, string deletedName, DateTimeOffset updatedAt) =>
            CreateQuery()
                .Emit(Update).Table()
                .Emit(Set)
                .Col(u => u.FirstName).Emit(Equal).Param(u => u.FirstName, deletedName).Emit(Comma)
                .Col(u => u.LastName).Emit(Equal).Emit(Null).Emit(Comma)
                .Col(u => u.Email).Emit(Equal).Emit(Null).Emit(Comma)
                .Col(u => u.PhoneNumber).Emit(Equal).Emit(Null).Emit(Comma) // занулите остальные ваши поля в UserEntity
                .Col(u => u.IsDeleted).Emit(Equal).Param(u => u.IsDeleted, true).Emit(Comma) // <-- пишет 1 в SQLite
                .Col(u => u.UpdatedAt).Emit(Equal).Param(u => u.UpdatedAt, updatedAt)
                .Emit(Where).Col(u => u.Id).Emit(Equal).Param(u => u.Id, id)
                .Build();

    }
}
