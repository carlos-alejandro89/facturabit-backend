using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FacturaBit.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSatCatalogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sat_formas_pago",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    clave = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    guid = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sat_formas_pago", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sat_metodos_pago",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    clave = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    guid = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sat_metodos_pago", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sat_unidades_medida",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    clave = table.Column<string>(type: "text", nullable: false),
                    nombre_unidad = table.Column<string>(type: "text", nullable: false),
                    descripcion_uso = table.Column<string>(type: "text", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    guid = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sat_unidades_medida", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sat_usos_cfdi",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    clave = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    guid = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sat_usos_cfdi", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "sat_formas_pago",
                columns: new[] { "id", "clave", "descripcion", "guid", "is_active" },
                values: new object[,]
                {
                    { 1, "01", "EFECTIVO", "5b3edb90-7ccf-40be-8e3a-75246c6aa39d", true },
                    { 2, "02", "CHEQUE NOMINATIVO", "ed06fc6e-be29-4631-9cbf-6f48313f9656", true },
                    { 3, "03", "TRANSFERENCIA ELECTRÓNICA DE FONDOS", "9e3b41b5-1e8c-4e30-a12d-d79052c486df", true },
                    { 4, "04", "TARJETA DE CRÉDITO", "0cba3df3-ed75-4090-85e2-fbb99c5910a9", true },
                    { 5, "05", "MONEDERO ELECTRÓNICO", "2e8fc839-bc86-40c9-9bf6-f34e7aedf64f", true },
                    { 6, "06", "DINERO ELECTRÓNICO", "8801bf46-8c7f-4875-94de-95799a693356", true },
                    { 7, "08", "VALES DE DESPENSA", "e9be377a-1449-4855-a2b8-23613ea9dc54", true },
                    { 8, "12", "DACIÓN EN PAGO", "12350be9-f332-42af-bc2c-0ee0e68be584", true },
                    { 9, "13", "PAGO POR SUBROGACIÓN", "e45c486e-7910-4421-aa3f-497824e05bc4", true },
                    { 10, "14", "PAGO POR CONSIGNACIÓN", "9637d0eb-4abf-420e-975d-2d2244d6c5b7", true },
                    { 11, "15", "CONDONACIÓN", "2b143fe9-f9ac-45e9-837f-b8af8de28281", true },
                    { 12, "17", "COMPENSACIÓN", "5ec14461-9619-4e49-9148-4379d857076d", true },
                    { 13, "23", "NOVACIÓN", "4a899dff-e216-46e5-8990-cc162ff4e709", true },
                    { 14, "24", "CONFUSIÓN", "e218705b-3461-4fab-a182-1e3e3219f630", true },
                    { 15, "25", "REMISIÓN DE DEUDA", "0af5b7b0-5b4b-4865-a06d-2ef17619707c", true },
                    { 16, "26", "PRESCRIPCIÓN O CADUCIDAD", "a5d9f4a6-211c-4d48-ab06-ba11b16a38ca", true },
                    { 17, "27", "A SATISFACCIÓN DEL ACREEDOR", "1954c4d2-c287-4f46-8bd1-691f0d4bdadf", true },
                    { 18, "28", "TARJETA DE DÉBITO", "570992be-69f8-4839-8415-ebcfcc444e42", true },
                    { 19, "29", "TARJETA DE SERVICIOS", "204c2355-0b23-40a7-8f2e-7111c34c504f", true },
                    { 20, "30", "APLICACIÓN DE ANTICIPOS", "7d228fcd-9214-4c9a-9e07-1b155ef3010b", true },
                    { 21, "31", "INTERMEDIARIO PAGOS", "5b2b05b5-b996-4da3-905c-9839002a72d9", true },
                    { 22, "99", "POR DEFINIR", "3ee7cf49-583b-43a6-a5a6-9bc648cf990b", true }
                });

            migrationBuilder.InsertData(
                table: "sat_metodos_pago",
                columns: new[] { "id", "clave", "descripcion", "guid", "is_active" },
                values: new object[,]
                {
                    { 1, "PUE", "PAGO EN UNA SOLA EXHIBICIÓN", "9fd94ce1-304e-4706-966c-23966dfbc702", true },
                    { 2, "PPD", "PAGO EN PARCIALIDADES O DIFERIDO", "78bc758c-1864-4df1-bb37-bc3cd18eba7b", true }
                });

            migrationBuilder.InsertData(
                table: "sat_unidades_medida",
                columns: new[] { "id", "clave", "created_at", "descripcion_uso", "guid", "is_active", "nombre_unidad", "updated_at" },
                values: new object[,]
                {
                    { 1, "H2", new DateTime(2022, 4, 29, 17, 21, 55, 0, DateTimeKind.Utc), "MEDIO LITRO", "e8dfddaa-078b-4868-a09f-4240f1d25be2", true, "MEDIO LITRO", new DateTime(2026, 3, 6, 3, 8, 5, 0, DateTimeKind.Utc) },
                    { 2, "LTR", new DateTime(2022, 4, 29, 17, 21, 55, 0, DateTimeKind.Utc), "LITRO", "0fc828ce-6847-4658-99bd-f065ea9b5fea", true, "LITRO", new DateTime(2026, 3, 6, 3, 8, 5, 0, DateTimeKind.Utc) },
                    { 3, "H87", new DateTime(2022, 4, 29, 17, 21, 55, 0, DateTimeKind.Utc), "PIEZA", "ed5180cb-78de-4f13-81f1-8ce5305ba506", true, "PIEZA", new DateTime(2026, 3, 6, 3, 8, 5, 0, DateTimeKind.Utc) },
                    { 4, "KGM", new DateTime(2022, 4, 29, 17, 21, 55, 0, DateTimeKind.Utc), "KILOGRAMO", "69a62d2b-07ca-432c-bf88-95e2180556b7", true, "KILOGRAMO", new DateTime(2026, 3, 6, 3, 8, 5, 0, DateTimeKind.Utc) },
                    { 5, "MTR", new DateTime(2022, 4, 29, 17, 21, 55, 0, DateTimeKind.Utc), "METRO", "67a335dd-f8ef-498b-96a7-57cb7216bfbf", true, "METRO", new DateTime(2026, 3, 6, 3, 8, 5, 0, DateTimeKind.Utc) },
                    { 6, "GLI", new DateTime(2022, 4, 29, 17, 21, 55, 0, DateTimeKind.Utc), "GALON", "4a023b57-d12f-459c-971f-1229dbeafe68", true, "GALON", new DateTime(2026, 3, 6, 3, 8, 5, 0, DateTimeKind.Utc) },
                    { 7, "XBX", new DateTime(2022, 4, 29, 17, 21, 55, 0, DateTimeKind.Utc), "CAJA", "3958333d-852f-4875-b4d8-8607de850e88", true, "CAJA", new DateTime(2026, 3, 6, 3, 8, 5, 0, DateTimeKind.Utc) },
                    { 8, "XKI", new DateTime(2022, 4, 29, 17, 21, 55, 0, DateTimeKind.Utc), "KIT", "380a7fb7-1e5b-4aba-9c18-9506c4f4458a", true, "KIT", new DateTime(2026, 3, 6, 3, 8, 5, 0, DateTimeKind.Utc) },
                    { 9, "XPK", new DateTime(2022, 4, 29, 17, 21, 55, 0, DateTimeKind.Utc), "PAQUETE", "1c7ce960-a0cf-4b90-9f42-02905a1aa53c", true, "PAQUETE", new DateTime(2026, 3, 6, 3, 8, 5, 0, DateTimeKind.Utc) },
                    { 10, "E48", new DateTime(2022, 4, 29, 17, 21, 55, 0, DateTimeKind.Utc), "UNIDAD DE SERVICIO", "8a9829f1-24b6-42c3-bcad-0e2078d3df01", true, "UNIDAD DE SERVICIO", new DateTime(2026, 3, 6, 3, 8, 5, 0, DateTimeKind.Utc) },
                    { 11, "XLT", new DateTime(2022, 4, 29, 17, 21, 55, 0, DateTimeKind.Utc), "LOTE", "aaa67487-b531-4f2f-9094-ec08da20e19e", true, "LOTE", new DateTime(2026, 3, 6, 3, 8, 5, 0, DateTimeKind.Utc) },
                    { 12, "ACT", new DateTime(2022, 4, 29, 17, 21, 55, 0, DateTimeKind.Utc), "ACTIVIDAD", "908e1cea-da2d-4ddb-b719-60dd14c227a0", true, "ACTIVIDAD", new DateTime(2026, 3, 6, 3, 8, 5, 0, DateTimeKind.Utc) },
                    { 13, "MTK", new DateTime(2022, 4, 29, 17, 21, 55, 0, DateTimeKind.Utc), "MTR CUADRADO", "db210696-e761-4f7b-adfa-66bc660ed349", true, "MTR CUADRADO", new DateTime(2026, 3, 6, 3, 8, 5, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "sat_usos_cfdi",
                columns: new[] { "id", "clave", "descripcion", "guid", "is_active" },
                values: new object[,]
                {
                    { 1, "G01", "ADQUISICIÓN DE MERCANCIAS", "1131a51f-1686-48cc-b334-ed120085a08b", true },
                    { 2, "G02", "DEVOLUCIONES, DESCUENTOS O BONIFICACIONES", "8d34971d-a35a-4257-8267-490041a52b66", false },
                    { 3, "G03", "GASTOS EN GENERAL", "b752147c-2ee8-4a0f-a7c3-e743ebc0a1cf", true },
                    { 4, "I01", "CONSTRUCCIONES", "5f26e4a2-b17f-4437-8614-bd4e50748cac", true },
                    { 5, "I02", "MOBILARIO Y EQUIPO DE OFICINA POR INVERSIONES", "cab1d40f-a0fd-4b78-8113-b6b294caaa2c", false },
                    { 6, "I03", "EQUIPO DE TRANSPORTE", "e64b9b74-f672-423c-8e82-8bff239c5e07", false },
                    { 7, "I04", "EQUIPO DE COMPUTO Y ACCESORIOS", "03185781-b39c-49bf-835d-8a5bfb7ff13a", false },
                    { 8, "I05", "DADOS, TROQUELES, MOLDES, MATRICES Y HERRAMENTAL", "10823ec2-e436-444c-af35-13b7047e9861", false },
                    { 9, "I06", "COMUNICACIONES TELEFÓNICAS", "867389bd-a498-4ed2-a13b-d7ca233464f3", false },
                    { 10, "I07", "COMUNICACIONES SATELITALES", "0a0aa287-7d4b-44d0-a178-1553f9d7ad8d", false },
                    { 11, "I08", "OTRA MAQUINARIA Y EQUIPO", "81fbe5c2-d109-4895-838b-e5703b9b3ba6", false },
                    { 12, "D01", "HONORARIOS MÉDICOS, DENTALES Y GASTOS HOSPITALARIOS.", "e3739c4f-5555-42e1-b39e-83f5a923425c", false },
                    { 13, "D02", "GASTOS MÉDICOS POR INCAPACIDAD O DISCAPACIDAD", "bd654dd4-be74-4613-b4e3-1055ed0b2917", false },
                    { 14, "D03", "GASTOS FUNERALES.", "70bd41b4-1f65-4096-9da9-55a23fdd664b", false },
                    { 15, "D04", "DONATIVOS.", "96eef9ac-10c9-4507-a253-ba79d7106f0f", false },
                    { 17, "D06", "APORTACIONES VOLUNTARIAS AL SAR.", "796d5162-d58f-43b1-bc1c-0b2095a264a2", false },
                    { 18, "D07", "PRIMAS POR SEGUROS DE GASTOS MÉDICOS.", "e2c0dd84-30b6-43a4-a4e2-e86a3a4db442", false },
                    { 19, "D08", "GASTOS DE TRANSPORTACIÓN ESCOLAR OBLIGATORIA.", "3599feb2-81d8-440b-ace2-7d87cdc83563", false },
                    { 21, "D10", "PAGOS POR SERVICIOS EDUCATIVOS (COLEGIATURAS)", "6437672a-1eaa-4107-bcc7-898688a016ec", false },
                    { 22, "P01", "POR DEFINIR", "3d06f63a-acf0-4a1b-ab91-b2bc2ea0f584", true },
                    { 23, "S01", "SIN EFECTOS FISCALES", "1c3f5600-db40-41cc-9898-bbbb3eead8b9", true }
                });

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sat_formas_pago");

            migrationBuilder.DropTable(
                name: "sat_metodos_pago");

            migrationBuilder.DropTable(
                name: "sat_unidades_medida");

            migrationBuilder.DropTable(
                name: "sat_usos_cfdi");
        }
    }
}
