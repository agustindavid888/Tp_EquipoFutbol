/*
 * Created by SharpDevelop.
 * User: user
 * Date: 30/10/2025
 * Time: 21:08
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections;
namespace ClubDeFutbol
{
	/// <summary>
	/// Description of Equipo.
	/// </summary>
	public class Equipo
	{
		private string nombre;
		private string categoria;   
		private int codigoInterno;  
		private string tipoCompetencia;   
		private double estadoCampaña;    
		private string directorTecnico;
		private double presupuesto;
		private	Capitan capitan;
		private ArrayList jugadores;
		
		private static Random rnd = new Random(); // codigo aleatorio
		
		public Equipo(string nombre, string categoria, string tipoCompetencia,double estadoCampaña, string directorTecnico, double presupuesto)
		{
			this.nombre = nombre;
			this.categoria = categoria;
			this.tipoCompetencia = tipoCompetencia;
			this.estadoCampaña = estadoCampaña;
			this.directorTecnico = directorTecnico;
			this.presupuesto = presupuesto;
			this.capitan = null;
			jugadores = new ArrayList();
			this.codigoInterno = rnd.Next(100, 1000); // número entre 100 y 999
			
		}
		
		public string Nombre
		{
			get { return nombre; }
			set { nombre = value; }
		}

		public string Categoria
		{
			get { return categoria; }
			set { categoria = value; }
		}

		public int CodigoInterno
		{
			get { return codigoInterno; }
			set { codigoInterno = value; }
		}

		public string TipoCompetencia
		{
			get { return tipoCompetencia; }
			set { tipoCompetencia = value; }
		}

		public double EstadoCampaña
		{
			get { return estadoCampaña; }
			set { estadoCampaña = value; }
		}

		public string DirectorTecnico
		{
			get { return directorTecnico; }
			set { directorTecnico = value; }
		}

		public double Presupuesto
		{
			get { return presupuesto; }
			set { presupuesto = value; }
		}
		
		public Capitan Capitan
		{
			get{ return capitan; }
			set{ capitan = value; }
		}
		
		public ArrayList Jugadores
		{
			get { return jugadores; }
			set { jugadores = value; }
		}
		
		public void AgregarJugadorEquipo(Jugador j)
		{
			jugadores.Add(j);
		}
		
		public bool EliminarJugadorEquipo(Jugador j)
		{
			if (jugadores.Contains(j))
			{
				jugadores.Remove(j);
				return true;
			}
			return false;
		}
		
		

		
		
		

		
	}
}
