using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _1ceGra4pe;
using System.Data.OleDb;
using System.Data;

namespace ViewModel
{
    public class AdminTblDB : PersonTblDB
    {
        public AdminTblList SelectAll()
        {
            command.CommandText = @"
            SELECT PersonTbl.*, AdminTbl.ID AS ID
            FROM PersonTbl
            INNER JOIN AdminTbl
            ON PersonTbl.ID = AdminTbl.ID";

            return new AdminTblList(base.Select());
        }
        static private AdminTblList list = new AdminTblList();
        public static AdminTbl SelectById(int id)
        {
            AdminTblDB songTbl = new AdminTblDB();
            list = songTbl.SelectAll();
            AdminTbl g = list.Find(item => item.Id == id);
            return g;

        }
        public override BaseEntity NewEntity()
        {
            return new AdminTbl();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            AdminTbl a = entity as AdminTbl;
            base.CreateModel(entity);
            return entity;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            AdminTbl admin = entity as AdminTbl;

            if (admin != null)
            {
                string sqlStr = "DELETE FROM AdminTbl WHERE ID=@id";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@id", admin.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            AdminTbl admin = entity as AdminTbl;

            if (admin != null)
            {
                string sqlStr = "INSERT INTO AdminTbl (ID) VALUES (@id)";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@id", admin.Id));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            AdminTbl admin = entity as AdminTbl;

            if (admin != null)
            {
                string sqlStr = "UPDATE AdminTbl SET [ID]=@id WHERE ID=@id";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@id", admin.Id));
                cmd.Parameters.Add(new OleDbParameter("@id", admin.Id));
            }
        }

        public override void Update(BaseEntity entity)
        {
            AdminTbl admin = entity as AdminTbl;

            if (admin != null)
            {
                updated.Add(new ChangeEntity(base.CreateUpdatedSQL, entity));
            }
        }

        public override void Insert(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();

            if (entity != null && entity.GetType() == reqEntity.GetType())
            {
                inserted.Add(new ChangeEntity(base.CreateInsertdSQL, entity));
                inserted.Add(new ChangeEntity(this.CreateInsertdSQL, entity));
            }
        }
        public override void Delete(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();

            if (entity != null && entity.GetType() == reqEntity.GetType())
            {
                deleted.Add(new ChangeEntity(this.CreateDeletedSQL, entity));
                deleted.Add(new ChangeEntity(base.CreateDeletedSQL, entity));
            }
        }
    }
}
