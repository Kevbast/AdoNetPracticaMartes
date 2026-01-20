using AdoNetPracticaMartes.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using NetCoreAdoNet.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

#region PROCEDIMIENTOS HOSPITAL
/*
 alter procedure SP_ALL_HOSPITALES
as
	select * from HOSPITAL
go

create procedure SP_EMPLEADOS_HOSPITALES_OUT
(@nombre NVARCHAR(50),
@suma int OUT,
@media int OUT,
@personas int OUT)
as
	declare @hospital_cod int
	select @hospital_cod = HOSPITAL_COD from HOSPITAL where NOMBRE=@nombre
	--LA CONSULTA DEL PROCEDIMIENTO DE HOSPITAL PARA QUE NOS DEVUELVA PLANTILLA Y DOCTOR
	select PLANTILLA.*,DOCTOR.* from PLANTILLA inner join DOCTOR on PLANTILLA.HOSPITAL_COD=DOCTOR.HOSPITAL_COD where DOCTOR.HOSPITAL_COD=@hospital_cod
	--RELLENAMOS LAS VARIABLES DE SALIDA OUT
	select @suma=ISNULL(SUM(P.SALARIO+D.SALARIO),0),@media=ISNULL(AVG(P.SALARIO+D.SALARIO),0),
	@personas=COUNT(P.EMPLEADO_NO + D.DOCTOR_NO) from PLANTILLA AS P inner join DOCTOR AS D 
	on P.HOSPITAL_COD=D.HOSPITAL_COD where D.HOSPITAL_COD=@hospital_cod
go

SELECT*FROM PLANTILLA
SELECT * FROM DOCTOR


declare @suma int 
declare @media int 
declare @personas int 
EXEC SP_EMPLEADOS_HOSPITALES_OUT 'La paz', @suma OUTPUT, @media OUTPUT, @personas OUTPUT 

print @suma
print @media
print @personas

------------------------------AL FINAL LO CAMBIAMOS------------------
alter procedure SP_EMPLEADOS_HOSPITALES_OUT
(@nombre NVARCHAR(50),
@suma int OUT,
@media int OUT,
@personas int OUT)
as
	declare @hospital_cod int
	select @hospital_cod = HOSPITAL_COD from HOSPITAL where NOMBRE=@nombre
	--LA CONSULTA DEL PROCEDIMIENTO DE HOSPITAL PARA QUE NOS DEVUELVA PLANTILLA Y DOCTOR
	IF @hospital_cod IS NOT NULL
	BEGIN
 
		select APELLIDO,ESPECIALIDAD,SALARIO
		from DOCTOR where HOSPITAL_COD=@hospital_cod
		union
		select APELLIDO,FUNCION,SALARIO
		from PLANTILLA where HOSPITAL_COD=@hospital_cod
 
		SELECT 
        @suma = ISNULL(SUM(SALARIO), 0),
        @media = ISNULL(AVG(SALARIO), 0),
        @personas = COUNT(*)
    FROM (
        SELECT SALARIO
        FROM DOCTOR
        WHERE HOSPITAL_COD = @hospital_cod
        UNION ALL
        SELECT SALARIO
        FROM PLANTILLA
        WHERE HOSPITAL_COD =@hospital_cod)
     AS salarios
 
	END
	ELSE
	BEGIN
		PRINT 'NO EXISTE EL HOSPITAL'
	END
go


 */
#endregion

namespace AdoNetPracticaMartes.Repositories
{
    public class RepositoryHospitalDoctoresPlantilla
    {
		SqlConnection cn;
		SqlCommand com;
		SqlDataReader reader;

		public RepositoryHospitalDoctoresPlantilla()
		{
			//IMPLEMENTAMOS EL MÉTODO STATIC
			IConfiguration configuration = HelperConfiguration.GetConfiguration();
			string connectionString = configuration.GetConnectionString("SqlLocalTajamar");
			this.cn = new SqlConnection(connectionString);
			this.com = new SqlCommand();
			this.com.Connection = this.cn;
		}
		//GET HOSPITALES
		public async Task<List<string>> GetHospitalesAsync()
		{
			string sql = "SP_ALL_HOSPITALES";
			this.com.CommandType = CommandType.StoredProcedure;
			this.com.CommandText = sql;

			await this.cn.OpenAsync();
			this.reader = await this.com.ExecuteReaderAsync();
			//CREAMOS UNA LIST
			List<string> hospitales = new List<string>();
			while (await this.reader.ReadAsync())
			{
				string nombre = this.reader["NOMBRE"].ToString();
				hospitales.Add(nombre);
			}
			await this.reader.CloseAsync();
			await this.cn.CloseAsync();

			return hospitales;

		}

		//GETEMPLEADOS DOCTORES Y PLANTILLA

		public async Task<DoctoresPlantillaOut> 
			GetDoctoresPlantillaModelAsync(string nombrehospital)
		{
            string sql = "SP_EMPLEADOS_HOSPITALES_OUT";
            //TENEOS UN PARAMETRO DE ENTRADA,POR DEFECTO TODOS SON DE ENTRADA,
            //PODEMOS SEGUIR UTILIZANDO ADDWITHVALUE CON DICHO PARAMETRO
            //this.com.Parameters.AddWithValue("@nombre",nombre);//esto vale tmb
            SqlParameter pamNombre = new SqlParameter();
            pamNombre.ParameterName = "@nombre";
			pamNombre.Value = nombrehospital;

			this.com.Parameters.Add(pamNombre);

            SqlParameter pamSuma = new SqlParameter();
            pamSuma.ParameterName = "@suma";
            pamSuma.Value = 0;//tendremos que hacerlo para que no nos de error string[1]
            //QUÉ VALUE ENVIAMOS AL PROCEDIMIENTO??
            pamSuma.Direction = ParameterDirection.Output;
            this.com.Parameters.Add(pamSuma);

            SqlParameter pamMedia = new SqlParameter();
            pamMedia.ParameterName = "@media";
            pamMedia.Value = 0;//tendremos que hacerlo para que no nos de error string[1]
            //QUÉ VALUE ENVIAMOS AL PROCEDIMIENTO??
            pamMedia.Direction = ParameterDirection.Output;
            this.com.Parameters.Add(pamMedia);

            SqlParameter pamPersonas = new SqlParameter();
            pamPersonas.ParameterName = "@personas";
            pamPersonas.Value = 0;//tendremos que hacerlo para que no nos de error string[1]
            //QUÉ VALUE ENVIAMOS AL PROCEDIMIENTO??
            pamPersonas.Direction = ParameterDirection.Output;
            this.com.Parameters.Add(pamPersonas);

            //A JUGAR
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
			//CREAMOS EL OBJETO 
			DoctoresPlantillaOut model = new DoctoresPlantillaOut();

            while (await this.reader.ReadAsync())
            {
                string apellido = this.reader["APELLIDO"].ToString();
                string especialidad = this.reader["ESPECIALIDAD"].ToString();
                string salario = this.reader["SALARIO"].ToString();
                model.Datos.Add(apellido+"--"+especialidad+"--"+salario);//RECORDAR INICIALIZARLO ANTES
            }
			await this.reader.CloseAsync();//cerramos antes

            //DIBUJAMOS LOS PARAMETROS,sustituimos por model aquí tmb
            //ESTABLECEMOS LOS DATOS
            model.SumaSalarial = int.Parse(pamSuma.Value.ToString());
            model.MediaSalarial = int.Parse(pamMedia.Value.ToString());
            model.Personas = int.Parse(pamPersonas.Value.ToString());
			//LIBERAMOS LA CONEXION
			await this.cn.CloseAsync();
			this.com.Parameters.Clear();
			//devolvemos el model
			return model;

        }



    }
}
