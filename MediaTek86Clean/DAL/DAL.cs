using System;
using System.Collections.Generic;
using MediaTek86Clean.Models;
using MySql.Data.MySqlClient;

namespace MediaTek86Clean.DAL
{
    public class DAL
    {
        private MySqlConnection connexion = new MySqlConnection("server=localhost;database=mediatek86;uid=root;pwd=;");
        private static List<Personnel> personnels = new List<Personnel>();
        public List<Personnel> GetAllPersonnel()
        {
            List<Personnel> liste = new List<Personnel>();
            connexion.Open();
            MySqlCommand cmd = new MySqlCommand("SELECT idPersonnel, nom, prenom FROM personnel", connexion);
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Personnel p = new Personnel();
                p.IdPersonnel = reader.GetInt32(0);
                p.Nom = reader.GetString(1);
                p.Prenom = reader.GetString(2);
                liste.Add(p);
            }
            reader.Close();
            connexion.Close();
            return liste;
        }
        public void AjouterPersonnel(Personnel p)
        {
            personnels.Add(p);
        }
        public void UpdatePersonnel(Personnel p)
        {
            
            string sql = "UPDATE personnel  SET nom=@nom,prenom=@prenom WHERE IdPersonnel=@id";

            MySqlCommand cmd = new MySqlCommand(sql, connexion);

            cmd.Parameters.AddWithValue("@id", p.IdPersonnel);
            cmd.Parameters.AddWithValue("@nom", p.Nom);
            cmd.Parameters.AddWithValue("@prenom", p.Prenom);

            connexion.Open();
            cmd.ExecuteNonQuery();
            connexion.Close();
        }

        public void DeletePersonnel(int id)
        {
            connexion.Open();

            MySqlCommand cmd = new MySqlCommand("DELETE FROM personnel WHERE idPersonnel=@id", connexion);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            connexion.Close();

        }
        public List<Absence> GetAbsenceByPersonnel(int idPersonnel)
        {
            List<Absence> liste = new List<Absence>();

            connexion.Open();
            string sql = @"SELECT idpersonnel, datedebut, datefin, idmotif FROM absence WHERE idpersonnel = @id";

            MySqlCommand cmd = new MySqlCommand(sql, connexion);
            cmd.Parameters.AddWithValue("@id", idPersonnel);

            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Absence a = new Absence();

                a.IdPersonnel = Convert.ToInt32(reader["idpersonnel"]);
                a.DateDebut = Convert.ToDateTime(reader["datedebut"]);
                a.DateFin = Convert.ToDateTime(reader["datefin"]);
                a.IdMotif = Convert.ToInt32(reader["idmotif"]);

                liste.Add(a);
            }
            reader.Close();
            connexion.Close();

            return liste;
        }
            
       

    }
}