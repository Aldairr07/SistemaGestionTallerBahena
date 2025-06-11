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
		+Sexo : GenderEnum
		+IsEnabled : bool
	}
	class Carro{
		+Id : int
		+IdCliente : int
		+Modelo : string
		+Año : DateOnly
		+Marca : string
	}
	class Empleado{
		+Id : int
		+Nombre : string
		+FechaNacimiento : DateOnly
		+Sexo : GenderEnum
	}

	class Servicio{
		+Id : int
		+IdCliente : int 
		+IdCarro : int
		+Nombre : string
		+Descripcion : string
		+Tipo : ServicioEnum
		+Estatus : EstatusEnum
		+PiezasUtilizadas : List~Piezas~
		+FechaAgendada : DateOnly
		+FechaInicio : DateOnly
		+FechaConclusion : DateOnly
		+ProximoServicio : DateOnly?
		+FechaEntrega : DateOnly
		+PrecioServicio : decimal 
		+PrecioTotal : decimal 
		+Adeudo : decimal?
	}
	
	class Pago{
		+Id : int
		+IdServicio : int
		+Monto : decimal
		+Anticipo : decimal?
		+FechaPago : DateOnly
	}


	class Producto{
		+Id : int
		+IdServicio : int
		+Categoria : CategoriaEmum
		+Nombre : string
		+Marca : int
		+Refaccionaria : int
		+Precio : decimal
	}
	class Refaccionaria{
		+Id : int
		+IdProducto : int
		+Nombre : string 
		+Direccion : string 
		+Telefono : int
	}
	class Marca{
		+Id : int
		+IdProducto : int
		+Nombre : string
	}
 }
 Cliente "1"--> "1..*" Carro : has
 Cliente --> GenderEnum : has
 Cliente "1"--> "1..*"Servicio : has
 Empleado --> GenderEnum : has
 Carro  "1" --> "1..*"Servicio : has
 Servicio --> EstatusEnum : has
 Servicio "1" --> "1..*" Producto : has
 Servicio --> ServicioEnum : has
 Servicio "1"--> "1..*" Pago : has 
 Producto --> CategoriaEnum : has
 Producto "1"--> "1..*"Marca : has
 Producto "1"--> "1..*" Refaccionaria : has
   namespace TallerMecanicoBahena.Shared.Enums {
	class GenderEnum {
			<<enumeration>>
	    Otros : 0
        Hombre : 1
        Mujer : 2

	}
	class ServicioEnum{
		<<enumeration>>
		Preventivo : 0
		Correctivo : 1
		Reparacion : 2
	}

	class EstatusEnum{
		<<enumeration>>
		Espera : 0
		Servicio : 1
		Terminado : 2
	}
	class CategoriaEnum{
		<<enumeration>>
		Motor : 0
		Suspension : 1
		Direccion : 2
		Carburacion : 3
		Diferencial : 4
		Encendido : 5
		Enfriamiento : 6
		Frenos : 7
		Fuel Injection : 8
		Transmision : 9
		Miscelaneos : 10
	}
 }



