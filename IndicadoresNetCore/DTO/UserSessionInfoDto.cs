namespace IndicadoresNetCore.DTO
{
    public class UserSessionInfoDto
    {
        public int id_usuario { get; set; }
        public string nombreCompleto { get; set; }
        public string d_contrasena { get; set; }
        public string d_clave { get; set; }
        public string d_nombre { get; set; }
        public string d_apellidop { get; set; }
        public string d_apellidom { get; set; }
        public int id_dependencia { get; set; }
        public int id_rol { get; set; }
        public string email { get; set; }
        public string rol { get; set; }
        public string puesto { get; set; }
        public int Activo { get; set; }
        public string Dependencia { get; set; }
        public string id_dir { get; set; }
        public string Direccion { get; set; }
        public string id_depto { get; set; }
        public string Departamento { get; set; }
        public string IpMaquina { get; set; }
        public string NombreComputadora { get; set; }
        public string Navegador { get; set; }
    }
}
