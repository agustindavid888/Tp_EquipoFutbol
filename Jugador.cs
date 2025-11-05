/*
 * Created by SharpDevelop.
 * User: user
 * Date: 30/10/2025
 * Time: 21:07
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections;
namespace ClubDeFutbol
{
	/// <summary>
	/// Description of Jugador.
	/// </summary>
	public class Jugador
	{
		private string nombre;
		private string apellido;
		private int dni;
		private int numeroFicha;
		private double sueldo;
		private string posicion;  // arquero, defensor, mediocampista, delantero
		private bool esCapitan;		
		
		public Jugador(string nombre, string apellido, int dni, int numeroFicha, double sueldo, string posicion)
		{
			this.nombre = nombre;
			this.apellido = apellido;
			this.dni = dni;
			this.numeroFicha = numeroFicha;
			this.sueldo = sueldo;
			this.posicion = posicion;
			this.esCapitan = false;
		}
		public string Nombre
		{
			get { return nombre; }
			set { nombre = value; }
		}

		public string Apellido
		{
			get { return apellido; }
			set { apellido = value; }
		}

		public int Dni
		{
			get { return dni; }
			set { dni = value; }
		}

		public int NumeroFicha
		{
			get { return numeroFicha; }
			set { numeroFicha = value; }
		}

		public double Sueldo
		{
			get { return sueldo; }
			set { sueldo = value; }
		}

		public string Posicion
		{
			get { return posicion; }
			set { posicion = value; }
		}
		
		public bool EsCapitan
		{
			get { return esCapitan; }
			set { esCapitan = value; }
		}
		
		
	}
}
