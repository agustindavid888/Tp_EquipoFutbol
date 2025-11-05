/*
 * Created by SharpDevelop.
 * User: user
 * Date: 30/10/2025
 * Time: 21:12
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace ClubDeFutbol
{
	/// <summary>
	/// Description of Capitan.
	/// </summary>
	public class Capitan : Jugador
	{
		private double bonificacion;
		private GrupoEntrenamiento codigoGrupo;  // grupo que lidera
		
		public Capitan(string nombre, string apellido, int dni, int numeroFicha,double sueldo, string posicion, double bonificacion, GrupoEntrenamiento codigoGrupo) : base(nombre, apellido, dni, numeroFicha, sueldo, posicion)
		{
			this.bonificacion = bonificacion;
			this.codigoGrupo = codigoGrupo;
		}
		
		public double Bonificacion
		{
			get { return bonificacion; }
			set { bonificacion = value; }
		}

		public GrupoEntrenamiento CodigoGrupo
		{
			get { return codigoGrupo; }
			set { codigoGrupo = value; }
		}
	}
}
