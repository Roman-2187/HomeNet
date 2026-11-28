using HomeNetOrm.Interfaces.DbInfrastructure;
using HomeNetOrm.Models;
using System.Text;
using static HomeNetOrm.Enums.Sql;
using static HomeNetOrm.Enums.Sql.TriggerType;

namespace HomeNetOrm.DBProviders.Postgres
{
    internal static class PostgresSchemaExtensions
    {
        extension(ISchemaSqlGenerator _)
        {
            // 🧙‍♂️ Метод расширения вешается на интерфейс, но работает через транслятор Postgres!
            public string GenerateVersionFunctionSql(ISqlDialectTranslator translator)
            {
                var sb = new StringBuilder();

                // 1. Создаем глобальный счетчик в Postgres, если его еще нет
                sb.Append($"{translator.Translate(Create)} SEQUENCE IF NOT EXISTS {VersionSequenceName} START WITH 1; ");

                // 2. Пишем функцию, которая при любой операции выдает строке новое сквозное число
                sb.Append($"{translator.Translate(Create)} {translator.Translate(Replace)} ")
                    .Append($"{translator.Translate(Function)} {VersionFunctionName}() ")
                    .Append($"{translator.Translate(Returns)} {translator.Translate(CmdType.Trigger)} {translator.Translate(As)} $$ ")
                    .Append($"{translator.Translate(Begin)} ")

                    // 🧙‍♂️ Вот он — статический сквозной инкремент! Новое число при ЛЮБОМ действии
                    .Append($"{translator.Translate(New)}.version = nextval('{VersionSequenceName}'); ")

                    .Append($"RETURN {translator.Translate(New)}; ")
                    .Append($"{translator.Translate(End)} $$ ")
                    .Append($"{translator.Translate(Language)} {PostgresLanguageMarker};");

                return sb.ToString();
            }

            public string GenerateVersionTriggerSql(TableSchema schema, ISqlDialectTranslator translator)
            {
                ArgumentNullException.ThrowIfNull(schema);

                var cleanTableName = schema.TableName.Replace("\"", "").ToLowerInvariant();
                var triggerName = $"trg_{cleanTableName}_version";
                var formattedTable = translator.FormatTable(schema);

                var sb = new StringBuilder();
                sb.Append($"{translator.Translate(Create)} {translator.Translate(CmdType.Trigger)} {triggerName} ")
                    // 🎯 ТЕПЕРЬ СРАБАТЫВАЕТ И ПРИ ВСТАВКЕ, И ПРИ ОБНОВЛЕНИИ
                    .Append($"{translator.Translate(Before)} {translator.Translate(Insert)} OR {translator.Translate(Update)} ")
                    .Append($"{translator.Translate(TriggerType.On)} {formattedTable} ")
                    .Append($"{translator.Translate(ForEach)} {translator.Translate(Row)} ")
                    .Append($"{translator.Translate(Execute)} {VersionFunctionName}();");

                return sb.ToString();
            }
        }

        // =========================================================================
        // 🧰 ПОДВАЛ КЛАССА: Специфичные константы Postgres, спрятанные от обзора
        // =========================================================================
        private const string VersionSequenceName = "global_db_version_seq";
        private const string VersionFunctionName = "update_version_func";
        private const string PostgresLanguageMarker = "plpgsql";
    }
}
