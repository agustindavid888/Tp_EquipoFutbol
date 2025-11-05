/*
 * Created by SharpDevelop.
 * User: user
 * Date: 30/10/2025
 * Time: 21:15
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections;
namespace ClubDeFutbol
{
	/// <summary>
	/// Description of GrupoEntrenamiento.
	/// </summary>
	public class GrupoEntrenamiento
	{
		private int codigoEquipo;  
		private ArrayList jugadores;
		
		public GrupoEntrenamiento(int codigoEquipo)
		{
			jugadores = new ArrayList();
			this.codigoEquipo = codigoEquipo;
		}
		
		public int CodigoEquipo
		{
			get { return codigoEquipo; }
			set { codigoEquipo = value; }
		}

		public ArrayList Jugadores
		{
			get { return jugadores; }
		}
		
		public void agregarJugadorGrupoEntrenamiento( Jugador j)
		{
			jugadores.Add(j);
		}
		
		public bool EliminarJugadorEntrenamiento(Jugador j)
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
