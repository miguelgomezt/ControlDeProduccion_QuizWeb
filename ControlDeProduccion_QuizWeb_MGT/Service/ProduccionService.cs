using ControlDeProduccion_QuizWeb_MGT.Interface;
using ControlDeProduccion_QuizWeb_MGT.Models;

namespace ControlDeProduccion_QuizWeb_MGT.Service
{

    public class ProduccionService : IProduccionService
    {
        private static List<Produccion> _produccion = new List<Produccion>();

        // Obtener todas las producciones activas 
        public List<Produccion> GetAll()
        {
            return _produccion.Where(r => r.isActive == 1).ToList();
        }

        // Obtener las producciones por id
        public Produccion GetById(Guid id)
        {
            return _produccion.FirstOrDefault(r => r.id_produccion == id && r.isActive == 1); 
        }

        // Creamos una produccion
        public Produccion Create(Produccion produccion)
        {
            produccion.id_produccion = Guid.NewGuid();
            produccion.isActive = 1;

            _produccion.Add(produccion);
            return produccion;
        }

        //Actualizar producciones 
        public Produccion Update(Guid id, Produccion produccion)
        {
            var ProduccionExistente = _produccion.FirstOrDefault(r => r.id_produccion == id && r.isActive == 1); 
            if(ProduccionExistente == null)
            {
                return null; 
            }
            ProduccionExistente.nombre = produccion.nombre;
            ProduccionExistente.unidades_producidas = produccion.unidades_producidas;  

            return ProduccionExistente;
        }

        //Cancelar Produccion
        public Produccion Delete(Guid id)
        {
            var ProduccionExistente = _produccion.FirstOrDefault(r => r.id_produccion == id && r.isActive == 1);
            if (ProduccionExistente == null)
                return null;
            if (ProduccionExistente.isActive == 0)
                throw new Exception("La produccion ya esta cancelada");
            ProduccionExistente.isActive = 0;
            return ProduccionExistente; 
        }

        //Mirar si es defectuosa
        public bool ChangeStatus(Guid id)
        {
            var defectuosa = GetById(id);
            if (defectuosa == null)
                return false;
            defectuosa.isDefectuosa = defectuosa.isDefectuosa == 1 ? 0 : 1;
            return true; 
        }

        // Mirar el total de defectos 
        public Produccion id(Guid id)
        {
            var totalDefectos = 0;
            totalDefectos = _produccion.FirstOrDefault(r => r.isDefectuosa == 1);
            totalDefectos.Add(Produccion);

            return totalDefectos; 

        }
    }
}
