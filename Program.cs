/*
 * Created by SharpDevelop.
 * User: user
 * Date: 31/10/2025
 * Time: 11:44
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace ClubDeFutbol
{
	class Program
	{
		static void Main(string[] args)
		{
			// Crear club
			Club club = new Club("Club Unión");

			// Inicializar 8 grupos de entrenamiento
			for (int i = 0; i < 8; i++)
			{
				club.Grupos[i] = new GrupoEntrenamiento(0); // libre
			}

			int opcion;
			do
			{
				Console.WriteLine("\n==== MENÚ PRINCIPAL ====");
				Console.WriteLine("1) Crear equipo");
				Console.WriteLine("2) Fichar jugador");
				Console.WriteLine("3) Asignar capitan");
				Console.WriteLine("4) Dar de baja jugador");
				Console.WriteLine("5) Actualizar campaña del equipo");
				Console.WriteLine("6) Dar de baja DT o Capitán");
				Console.WriteLine("7) Reportes");
				Console.WriteLine("0) Salir");
				Console.Write("Seleccione opción: ");
				opcion = int.Parse(Console.ReadLine());

				switch (opcion)
				{
					case 1:
						CrearEquipo(club);
						break;
						
					case 2:
						FicharJugador(club);
						break;

					case 3:
						AsignarCapitan(club);
						break;

					case 4:
						DarBajaJugador(club);
						break;

					case 5:
						ActualizarCampaña(club);
						break;

					case 6:
						DarBajaDToCapitan(club);
						break;

					case 7:
						MenuReportes(club);
						break;

					case 0:
						Console.WriteLine("Saliendo...");
						break;

					default:
						Console.WriteLine("Opción inválida.");
						break;
				}

			} while (opcion != 0);
		}


		public static void CrearEquipo(Club club)
		{
			Console.WriteLine("Ingrese nombre del equipo:");
			string nombre = Console.ReadLine();

			Console.WriteLine("Ingrese categoría (Primera, Reserva, Sub-20, etc...):");
			string categoria = Console.ReadLine();

			Console.WriteLine("Ingrese tipo de competencia (Liga/Copa/Amistosos):");
			string tipo = Console.ReadLine();

			Console.WriteLine("Ingrese estado de campaña (en %):");
			double estado = double.Parse(Console.ReadLine());

			Console.WriteLine("Ingrese nombre del DT:");
			string dt = Console.ReadLine();

			Console.WriteLine("Ingrese presupuesto:");
			double presupuesto = double.Parse(Console.ReadLine());

			Equipo equipo = new Equipo(nombre, categoria, tipo, estado, dt, presupuesto);
			Console.WriteLine("Equipo creado con éxito. Código interno asignado automáticamente: " + equipo.CodigoInterno);
			club.Equipos.Add(equipo);
		}

		public static void FicharJugador(Club club)
		{
			Console.WriteLine("Ingrese nombre del jugador:");
			string nombre = Console.ReadLine();

			Console.WriteLine("Ingrese apellido:");
			string apellido = Console.ReadLine();

			Console.WriteLine("Ingrese DNI:");
			int dni = int.Parse(Console.ReadLine());

			Console.WriteLine("Ingrese número de ficha:");
			int ficha = int.Parse(Console.ReadLine());

			Console.WriteLine("Ingrese sueldo:");
			double sueldo = double.Parse(Console.ReadLine());

			Console.WriteLine("Ingrese posición (Arquero/Defensor/Mediocampista/Delantero):");
			string pos = Console.ReadLine();

			Console.WriteLine("Ingrese código del equipo:");
			int codigoEquipo = int.Parse(Console.ReadLine());

			Console.WriteLine("Ingrese número de grupo (0 a 7):");
			int numGrupo = int.Parse(Console.ReadLine());

			Jugador j = new Jugador(nombre, apellido, dni, ficha, sueldo, pos);

			if (club.FicharJugador(j, codigoEquipo, numGrupo))
				Console.WriteLine("Jugador fichado correctamente.");
			else
				Console.WriteLine("Error al fichar al jugador. Verifique equipo o grupo.");
		}
		
		public static void AsignarCapitan(Club club)
		{
			Console.WriteLine("Ingrese DNI del jugador a designar como capitán:");
			int dni = int.Parse(Console.ReadLine());

			// Buscar si existe el jugador
			Jugador jugadorEncontrado = null;
			foreach (Equipo eq in club.Equipos)
			{
				foreach (Jugador j in eq.Jugadores)
				{
					if (j.Dni == dni)
					{
						jugadorEncontrado = j;
						break;
					}
				}
				if (jugadorEncontrado != null) break;
			}

			if (jugadorEncontrado == null)
			{
				Console.WriteLine("Jugador no encontrado.");
				return;
			}

			Console.WriteLine("Ingrese código interno del equipo donde será capitán:");
			int codigoEquipo = int.Parse(Console.ReadLine());

			// Crear el Capitan (sin bonificación por ahora)
			Capitan cap = new Capitan(
				jugadorEncontrado.Nombre,
				jugadorEncontrado.Apellido,
				jugadorEncontrado.Dni,
				jugadorEncontrado.NumeroFicha,
				jugadorEncontrado.Sueldo,
				jugadorEncontrado.Posicion,
				0,   // bonificación
				null // grupo asignado se hace en Club
			);

			try
			{
				club.DesignarCapitan(cap, codigoEquipo);
				Console.WriteLine("Jugador asignado como capitán correctamente.");
			}
			catch (GrupoNoDisponibleException ex)
			{
				Console.WriteLine("Error: " + ex.Message);
			}
		}

		public static void DarBajaJugador(Club club)
		{
			Console.WriteLine("Ingrese el DNI del jugador a dar de baja:");
			int dni = int.Parse(Console.ReadLine());

			Jugador jugador = null;
			foreach (Jugador j in club.ObtenerTodosLosJugadores())
			{
				if (j.Dni == dni)
				{
					jugador = j;
					break;
				}
			}

			if (jugador != null && club.DarDeBajaJugador(jugador))
				Console.WriteLine("Jugador: " + jugador.Nombre + " " + jugador.Apellido + " dado de baja correctamente.");
			else
				Console.WriteLine("Jugador no encontrado.");
		}

		public static void ActualizarCampaña(Club club)
		{
			Console.WriteLine("Ingrese código del equipo:");
			int codigo = int.Parse(Console.ReadLine());

			Console.WriteLine("Ingrese nuevo estado de campaña (0 a 100):");
			double estado = double.Parse(Console.ReadLine());

			if (club.ActualizarEstadoCampaña(codigo, estado))
				Console.WriteLine("Estado de campaña actualizado.");
			else
				Console.WriteLine("Equipo no encontrado.");
		}

		public static void DarBajaDToCapitan(Club club)
		{
			Console.WriteLine("Ingrese si desea dar de baja un DT o Capitán (DT/Capitan):");
			string tipo = Console.ReadLine().ToLower();

			if (tipo == "dt")
			{
				Console.WriteLine("Ingrese nombre del DT:");
				string nombreDT = Console.ReadLine();
				if (club.DarDeBajaDT(nombreDT))
					Console.WriteLine("DT dado de baja correctamente.");
				else
					Console.WriteLine("DT no encontrado.");
			}
			else if (tipo == "capitan")
			{
				Console.WriteLine("Ingrese DNI del Capitán:");
				int dni = int.Parse(Console.ReadLine());
				Capitan cap = null;
				foreach (Capitan c in club.ObtenerCapitanes())
				{
					if (c.Dni == dni)
					{
						cap = c;
						break;
					}
				}

				if (cap != null && club.DarDeBajaCapitan(cap))
					Console.WriteLine("Capitán dado de baja correctamente.");
				else
					Console.WriteLine("Capitán no encontrado.");
			}
			else
			{
				Console.WriteLine("Opción inválida.");
			}
		}

		public static void MenuReportes(Club club)
		{
			int opcion;
			do
			{
				Console.WriteLine("\n---- SUBMENÚ DE REPORTES ----");
				Console.WriteLine("1) Listado de jugadores");
				Console.WriteLine("2) Equipos en competencia");
				Console.WriteLine("3) Equipos finalizados");
				Console.WriteLine("4) Capitanes");
				Console.WriteLine("5) Porcentaje equipos tipo 'Copa' no finalizados");
				Console.WriteLine("0) Volver");
				Console.Write("Seleccione opción: ");
				opcion = int.Parse(Console.ReadLine());

				switch (opcion)
				{
					case 1:
						foreach (string s in club.ReporteJugadores())
							Console.WriteLine(s);
						break;
					case 2:
						foreach (string s in club.ReporteEquiposEnCompetencia())
							Console.WriteLine(s);
						break;
					case 3:
						foreach (string s in club.ReporteEquiposFinalizados())
							Console.WriteLine(s);
						break;
					case 4:
						foreach (string s in club.ReporteCapitanes())
							Console.WriteLine(s);
						break;
					case 5:
						Console.WriteLine("Porcentaje: " + club.PorcentajeEquiposCopaNoFinalizados() + "%");
						break;
					case 0:
						break;
					default:
						Console.WriteLine("Opción inválida.");
						break;
				}

			} while (opcion != 0);
		}
	}
}



