```mermaid
classDiagram

namespace TallerMecanicoBahena.Shared.Domain {

  class Cliente {
    +Id : int
    +Nombre : string 
    +Telefono : string
    +Email : string?
    +RFC : string?
    +FechaNacimiento : DateTime
    +Sexo : GeneroEnum
  }

  class Carro {
    +Id : int
    +IdCliente : int
    +Modelo : string
    +Año : DateOnly
    +Marca : string
  }

  class Empleado {
    +Id : int
    +Nombre : string
    +FechaNacimiento : DateOnly
    +Sexo : GeneroEnum
  }

  class Servicio {
    +Id : int
    +IdCliente : int 
    +IdCarro : int
    +Nombre : string
    +Descripcion : string
    +Tipo : ServicioEnum
    +Estatus : EstatusEnum
    +FechaAgendada : DateOnly
    +FechaInicio : DateOnly
    +FechaConclusion : DateOnly
    +ProximoServicio : DateOnly?
    +FechaEntrega : DateOnly
    +PrecioServicio : decimal 
    +PrecioTotal : decimal 
    +Adeudo : decimal?
  }

  class Pago {
    +Id : int
    +IdServicio : int
    +Monto : decimal
    +Anticipo : decimal?
    +FechaPago : DateOnly
  }

  class Producto {
    +Id : int
    +Nombre : string
    +Categoria : CategoriaEnum
    +Precio : decimal
    +IdMarca : int
    +IdRefaccionaria : int
  }

  class Refaccionaria {
    +Id : int
    +Nombre : string 
    +Direccion : string 
    +Telefono : string
  }

  class Marca {
    +Id : int
    +Nombre : string
  }

  class ServicioProducto {
    +ServicioId : int
    +ProductoId : int
    +Cantidad : int
    +PrecioUnitario : decimal
  }
}

Cliente "1" --> "1..*" Carro : tiene
Cliente "1" --> "1..*" Servicio : solicita
Cliente --> GeneroEnum : usa
Empleado --> GeneroEnum : usa
Carro "1" --> "1..*" Servicio : recibe
Servicio --> EstatusEnum : estado
Servicio --> ServicioEnum : tipo
Servicio "1" --> "1..*" Pago : pagos
Servicio "1" --> "1..*" ServicioProducto : usa
Producto "1" --> "1..*" ServicioProducto : relacionado
Producto --> CategoriaEnum : clasifica
Producto --> Marca : tiene
Producto --> Refaccionaria : comprado_en

namespace TallerMecanicoBahena.Shared.Enums {
  class GeneroEnum {
    <<enumeration>>
    PrefieroNoDecirlo : 0
    Hombre : 1
    Mujer : 2
  }

  class ServicioEnum {
    <<enumeration>>
    Preventivo : 0
    Correctivo : 1
    Reparacion : 2
  }

  class EstatusEnum {
    <<enumeration>>
    Espera : 0
    Servicio : 1
    Terminado : 2
  }

  class CategoriaEnum {
    <<enumeration>>
    Motor : 0
    Suspension : 1
    Direccion : 2
    Carburacion : 3
    Diferencial : 4
    Encendido : 5
    Enfriamiento : 6
    Frenos : 7
    FuelInjection : 8
    Transmision : 9
    Miscelaneos : 10
  }
}



