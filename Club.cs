/*
 * Created by SharpDevelop.
 * User: user
 * Date: 30/10/2025
 * Time: 21:16
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections;
namespace ClubDeFutbol
{
	/// <summary>
	/// Description of Club.
	/// </summary>
	public class Club
	{
		private string nombre;
		private ArrayList equipos;
		private GrupoEntrenamiento[] grupos;
		
		
		public Club(string nombre)
		{
			this.nombre = nombre;
			equipos = new ArrayList();
			grupos = new GrupoEntrenamiento[8];
			
		}
		
		public ArrayList Equipos
		{
			get { return equipos; }
		}

		public GrupoEntrenamiento[] Grupos
		{
			get { return grupos; }
		}
		
		public bool FicharJugador(Jugador j, int codigoEquipo, int numeroGrupo)
		{
			// buscar el equipo por código
			Equipo equipo = null;
			foreach (Equipo eq in equipos)
			{
				if (eq.CodigoInterno == codigoEquipo)
				{
					equipo = eq;
					break;
				}
			}
			if (equipo == null) return false; // no existe el equipo

			// verificar que el grupo exista
			if (numeroGrupo < 0 || numeroGrupo >= grupos.Length) return false;

			GrupoEntrenamiento grupo = grupos[numeroGrupo];

			// agregar jugador al equipo
			equipo.AgregarJugadorEquipo(j);

			// agregar jugador al grupo usando el método de GrupoEntrenamiento
			grupo.agregarJugadorGrupoEntrenamiento(j);

			return true;
		}
		
		public bool DarDeBajaJugador(Jugador j)
		{
			if (j == null) return false;

			bool eliminadoEquipo = false;
			bool eliminadoGrupo = false;

			// buscar y eliminar del equipo
			foreach (Equipo eq in equipos)
			{
				if (eq.Jugadores.Contains(j))
				{
					eq.EliminarJugadorEquipo(j);
					eliminadoEquipo = true;
					break;
				}
			}

			// buscar y eliminar del grupo
			foreach (GrupoEntrenamiento g in grupos)
			{
				if (g.Jugadores.Contains(j))
				{
					g.EliminarJugadorEntrenamiento(j);
					eliminadoGrupo = true;
					break;
				}
			}

			return eliminadoEquipo && eliminadoGrupo;
		}
		
		public bool DesignarCapitan(Capitan c, int codigoEquipo)
		{
			if (c == null) return false;

			// buscar el equipo
			Equipo equipo = null;
			foreach (Equipo eq in equipos)
			{
				if (eq.CodigoInterno == codigoEquipo)
				{
					equipo = eq;
					break;
				}
			}
			if (equipo == null) return false; // equipo no existe

			// buscar un grupo libre
			GrupoEntrenamiento grupoLibre = null;
			foreach (GrupoEntrenamiento g in grupos)
			{
				if (g.CodigoEquipo == 0) // grupo libre
				{
					grupoLibre = g;
					break;
				}
			}

			// si no hay grupo libre : lanzar excepción
			if (grupoLibre == null)
				throw new GrupoNoDisponibleException("No hay grupos de entrenamiento disponibles para asignar al capitán.");

			// asignar capitán al equipo
			equipo.Capitan = c;
			
			// asignar grupo al capitán
			grupoLibre.CodigoEquipo = equipo.CodigoInterno;
			grupoLibre.agregarJugadorGrupoEntrenamiento(c);
			c.CodigoGrupo = grupoLibre;

			return true;
		}
		
		public ArrayList ReporteJugadores()
		{
			ArrayList lista = new ArrayList();

			for (int i = 0; i < grupos.Length; i++)
			{
				foreach (Jugador j in grupos[i].Jugadores)
				{
					string info = j.Nombre + " " + j.Apellido +
						" - Posición: " + j.Posicion +
						" - Grupo: " + i;
					lista.Add(info);
				}
			}

			return lista;
		}
		
		public ArrayList ReporteEquiposEnCompetencia()
		{
			ArrayList lista = new ArrayList();

			foreach (Equipo eq in equipos)
			{
				if (eq.EstadoCampaña < 100)
				{
					lista.Add(eq.Nombre + " (" + eq.Categoria + ")");
				}
			}

			return lista;
		}
		
		public ArrayList ReporteEquiposFinalizados()
		{
			ArrayList lista = new ArrayList();

			foreach (Equipo eq in equipos)
			{
				if (eq.EstadoCampaña >= 100)
				{
					lista.Add(eq.Nombre + " (" + eq.Categoria + ")");
				}
			}

			return lista;
		}
		
		public ArrayList ReporteCapitanes()
		{
			ArrayList lista = new ArrayList();

			foreach (Equipo eq in equipos)
			{
				if (eq.Capitan != null)
				{
					// buscar el índice del grupo de entrenamiento que lidera el capitán
					int indiceGrupo = -1;
					for (int i = 0; i < grupos.Length; i++)
					{
						if (grupos[i] == eq.Capitan.CodigoGrupo)
						{
							indiceGrupo = i;
							break;
						}
					}
 
					string info = eq.Capitan.Nombre + " " + eq.Capitan.Apellido + " - Equipo: " + eq.Nombre + " - Grupo: " + indiceGrupo;
					lista.Add(info);
				}
			}

			return lista;
		}
		
		public double PorcentajeEquiposCopaNoFinalizados()
		{
			int totalCopa = 0;
			int noFinalizados = 0;

			foreach (Equipo eq in equipos)
			{
				if (eq.TipoCompetencia.ToLower() == "copa")
				{
					totalCopa++;
					if (eq.EstadoCampaña < 100)
						noFinalizados++;
				}
			}

			if (totalCopa == 0) return 0;

			return (noFinalizados * 100.0) / totalCopa;
		}
		
		public bool ActualizarEstadoCampaña(int codigoEquipo, double nuevoPorcentaje)
		{
			// buscar el equipo
			Equipo equipoEncontrado = null;
			foreach (Equipo eq in equipos)
			{
				if (eq.CodigoInterno == codigoEquipo)
				{
					equipoEncontrado = eq;
					break;
				}
			}

			if (equipoEncontrado == null) return false; // equipo no encontrado

			// actualizar porcentaje
			equipoEncontrado.EstadoCampaña = nuevoPorcentaje;

			// 3 si llega a 100 o más, marcar como finalizado
			if (equipoEncontrado.EstadoCampaña >= 100)
			{
				equipoEncontrado.EstadoCampaña = 100; // asegurar que sea 100
			}

			return true;
		}
		
		public bool DarDeBajaDT(string nombreDT)
		{
			bool encontrado = false;

			foreach (Equipo eq in equipos)
			{
				if (eq.DirectorTecnico != null && eq.DirectorTecnico.ToLower() == nombreDT.ToLower())
				{
					eq.DirectorTecnico = null; // el equipo queda sin DT
					encontrado = true;
				}
			}

			return encontrado; // true si se dio de baja al menos un DT
		}
		
		public bool DarDeBajaCapitan(Capitan c)
		{
			if (c == null)
				return false;

			bool eliminado = false;

			// quitar del equipo
			foreach (Equipo eq in equipos)
			{
				if (eq.Capitan == c)
				{
					eq.Capitan = null; // equipo queda sin capitán
					eliminado = true;
					break;
				}
			}

			// liberar grupo de entrenamiento asignado
			if (c.CodigoGrupo != null)
			{
				GrupoEntrenamiento grupo = c.CodigoGrupo;
				grupo.Jugadores.Remove(c);   
				grupo.CodigoEquipo = 0;      // grupo queda libre
			}

			return eliminado;
		}
		
		public ArrayList ObtenerTodosLosJugadores()
		{
			ArrayList lista = new ArrayList();
			foreach (GrupoEntrenamiento g in grupos)
			{
				foreach (Jugador j in g.Jugadores)
				{
					lista.Add(j);
				}
			}
			return lista;
		}
		
		public ArrayList ObtenerCapitanes()
		{
			ArrayList lista = new ArrayList();
			foreach (Equipo eq in equipos)
			{
				if (eq.Capitan != null)
				{
					lista.Add(eq.Capitan);
				}
			}
			return lista;
		}
		
		
	}
}

