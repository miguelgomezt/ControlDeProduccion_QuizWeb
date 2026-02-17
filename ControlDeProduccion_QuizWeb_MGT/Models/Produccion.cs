using System.ComponentModel.DataAnnotations;

namespace ControlDeProduccion_QuizWeb_MGT.Models
{
    public class Produccion
    {
        [Required(ErrorMessage = "El id de la produccion es obligatorio")]
        public Guid id_produccion { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string nombre {  get; set; }

        [Required(ErrorMessage = "Debe decir la cantidad de unidades producidas")]
        public string unidades_producidas { get; set; }

        [Required(ErrorMessage = "Se debe decir si es defectuosa o no")]
        public int isDefectuosa {  get; set; }
        public int isActive { get; set; }
    }
}
