using System.ComponentModel.DataAnnotations;

namespace ToDo.Api.DTOx
{
    public class CreateToDoItemDto
    {
        [Required(ErrorMessage = "Se requiere un valor para el nombre.")]
        [StringLength(10, ErrorMessage = "El campo {0} debe tener entre {1] o menos caracteres.")]
        public string Name { get; set; } = string.Empty;

        //Esto se debe de borrar
        [Range (18, 65, ErrorMessage = "El campo {0} debe tener un valor entre {1} y {2}.")]
        public int Edad { get; set; }
    }
}
