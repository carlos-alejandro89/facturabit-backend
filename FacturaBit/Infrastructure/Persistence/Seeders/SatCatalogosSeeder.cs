using FacturaBit.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FacturaBit.Infrastructure.Persistence.Seeders;

public static class SatCatalogosSeeder
{
    public static void SeedSatUsosCFDI(this ModelBuilder modelBuilder)
    {
        (int Id,string Clave,string Nombre,bool Activo,string Guid)[] data =
        [
            (1,"G01","ADQUISICIÓN DE MERCANCIAS",true,"1131a51f-1686-48cc-b334-ed120085a08b"),(2,"G02","DEVOLUCIONES, DESCUENTOS O BONIFICACIONES",false,"8d34971d-a35a-4257-8267-490041a52b66"),(3,"G03","GASTOS EN GENERAL",true,"b752147c-2ee8-4a0f-a7c3-e743ebc0a1cf"),(4,"I01","CONSTRUCCIONES",true,"5f26e4a2-b17f-4437-8614-bd4e50748cac"),(5,"I02","MOBILARIO Y EQUIPO DE OFICINA POR INVERSIONES",false,"cab1d40f-a0fd-4b78-8113-b6b294caaa2c"),(6,"I03","EQUIPO DE TRANSPORTE",false,"e64b9b74-f672-423c-8e82-8bff239c5e07"),(7,"I04","EQUIPO DE COMPUTO Y ACCESORIOS",false,"03185781-b39c-49bf-835d-8a5bfb7ff13a"),(8,"I05","DADOS, TROQUELES, MOLDES, MATRICES Y HERRAMENTAL",false,"10823ec2-e436-444c-af35-13b7047e9861"),(9,"I06","COMUNICACIONES TELEFÓNICAS",false,"867389bd-a498-4ed2-a13b-d7ca233464f3"),(10,"I07","COMUNICACIONES SATELITALES",false,"0a0aa287-7d4b-44d0-a178-1553f9d7ad8d"),(11,"I08","OTRA MAQUINARIA Y EQUIPO",false,"81fbe5c2-d109-4895-838b-e5703b9b3ba6"),(12,"D01","HONORARIOS MÉDICOS, DENTALES Y GASTOS HOSPITALARIOS.",false,"e3739c4f-5555-42e1-b39e-83f5a923425c"),(13,"D02","GASTOS MÉDICOS POR INCAPACIDAD O DISCAPACIDAD",false,"bd654dd4-be74-4613-b4e3-1055ed0b2917"),(14,"D03","GASTOS FUNERALES.",false,"70bd41b4-1f65-4096-9da9-55a23fdd664b"),(15,"D04","DONATIVOS.",false,"96eef9ac-10c9-4507-a253-ba79d7106f0f"),(17,"D06","APORTACIONES VOLUNTARIAS AL SAR.",false,"796d5162-d58f-43b1-bc1c-0b2095a264a2"),(18,"D07","PRIMAS POR SEGUROS DE GASTOS MÉDICOS.",false,"e2c0dd84-30b6-43a4-a4e2-e86a3a4db442"),(19,"D08","GASTOS DE TRANSPORTACIÓN ESCOLAR OBLIGATORIA.",false,"3599feb2-81d8-440b-ace2-7d87cdc83563"),(21,"D10","PAGOS POR SERVICIOS EDUCATIVOS (COLEGIATURAS)",false,"6437672a-1eaa-4107-bcc7-898688a016ec"),(22,"P01","POR DEFINIR",true,"3d06f63a-acf0-4a1b-ab91-b2bc2ea0f584"),(23,"S01","SIN EFECTOS FISCALES",true,"1c3f5600-db40-41cc-9898-bbbb3eead8b9")
        ];
        modelBuilder.Entity<SatUsosCFDI>().HasData(data.Select(x => new SatUsosCFDI { Id=x.Id, Clave=x.Clave, Descripcion=x.Nombre, IsActive=x.Activo, Guid=x.Guid }));
    }

    public static void SeedSatFormasPago(this ModelBuilder modelBuilder)
    {
        string[] nombres = ["EFECTIVO","CHEQUE NOMINATIVO","TRANSFERENCIA ELECTRÓNICA DE FONDOS","TARJETA DE CRÉDITO","MONEDERO ELECTRÓNICO","DINERO ELECTRÓNICO","VALES DE DESPENSA","DACIÓN EN PAGO","PAGO POR SUBROGACIÓN","PAGO POR CONSIGNACIÓN","CONDONACIÓN","COMPENSACIÓN","NOVACIÓN","CONFUSIÓN","REMISIÓN DE DEUDA","PRESCRIPCIÓN O CADUCIDAD","A SATISFACCIÓN DEL ACREEDOR","TARJETA DE DÉBITO","TARJETA DE SERVICIOS","APLICACIÓN DE ANTICIPOS","INTERMEDIARIO PAGOS","POR DEFINIR"];
        string[] claves = ["01","02","03","04","05","06","08","12","13","14","15","17","23","24","25","26","27","28","29","30","31","99"];
        string[] guids = ["5b3edb90-7ccf-40be-8e3a-75246c6aa39d","ed06fc6e-be29-4631-9cbf-6f48313f9656","9e3b41b5-1e8c-4e30-a12d-d79052c486df","0cba3df3-ed75-4090-85e2-fbb99c5910a9","2e8fc839-bc86-40c9-9bf6-f34e7aedf64f","8801bf46-8c7f-4875-94de-95799a693356","e9be377a-1449-4855-a2b8-23613ea9dc54","12350be9-f332-42af-bc2c-0ee0e68be584","e45c486e-7910-4421-aa3f-497824e05bc4","9637d0eb-4abf-420e-975d-2d2244d6c5b7","2b143fe9-f9ac-45e9-837f-b8af8de28281","5ec14461-9619-4e49-9148-4379d857076d","4a899dff-e216-46e5-8990-cc162ff4e709","e218705b-3461-4fab-a182-1e3e3219f630","0af5b7b0-5b4b-4865-a06d-2ef17619707c","a5d9f4a6-211c-4d48-ab06-ba11b16a38ca","1954c4d2-c287-4f46-8bd1-691f0d4bdadf","570992be-69f8-4839-8415-ebcfcc444e42","204c2355-0b23-40a7-8f2e-7111c34c504f","7d228fcd-9214-4c9a-9e07-1b155ef3010b","5b2b05b5-b996-4da3-905c-9839002a72d9","3ee7cf49-583b-43a6-a5a6-9bc648cf990b"];
        modelBuilder.Entity<SatFormaPago>().HasData(claves.Select((clave,i) => new SatFormaPago { Id=i+1, Clave=clave, Descripcion=nombres[i], IsActive=true, Guid=guids[i] }));
    }

    public static void SeedSatMetodosPago(this ModelBuilder modelBuilder) => modelBuilder.Entity<SatMetodoPago>().HasData(
        new SatMetodoPago { Id=1, Clave="PUE", Descripcion="PAGO EN UNA SOLA EXHIBICIÓN", IsActive=true, Guid="9fd94ce1-304e-4706-966c-23966dfbc702" },
        new SatMetodoPago { Id=2, Clave="PPD", Descripcion="PAGO EN PARCIALIDADES O DIFERIDO", IsActive=true, Guid="78bc758c-1864-4df1-bb37-bc3cd18eba7b" });
}
