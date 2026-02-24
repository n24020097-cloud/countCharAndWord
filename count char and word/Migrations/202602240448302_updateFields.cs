namespace count_char_and_word.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateFields : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Students", "StudentCode", c => c.String(nullable: false, maxLength: 5));
            AlterColumn("dbo.Students", "FirstName", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.Students", "LastName", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.Students", "NationalCode", c => c.String(nullable: false, maxLength: 10));
            AlterColumn("dbo.Students", "CreationTime", c => c.DateTime());
            AlterColumn("dbo.Teachers", "Mobile", c => c.String(nullable: false, maxLength: 11));
            AlterColumn("dbo.Teachers", "FirstName", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.Teachers", "LastName", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.Teachers", "NationalCode", c => c.String(nullable: false, maxLength: 10));
            AlterColumn("dbo.Teachers", "CreationTime", c => c.DateTime());
            CreateIndex("dbo.Students", "StudentCode", unique: true);
            CreateIndex("dbo.Students", "NationalCode", unique: true);
            CreateIndex("dbo.Teachers", "Mobile", unique: true);
            CreateIndex("dbo.Teachers", "NationalCode", unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Teachers", new[] { "NationalCode" });
            DropIndex("dbo.Teachers", new[] { "Mobile" });
            DropIndex("dbo.Students", new[] { "NationalCode" });
            DropIndex("dbo.Students", new[] { "StudentCode" });
            AlterColumn("dbo.Teachers", "CreationTime", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Teachers", "NationalCode", c => c.String());
            AlterColumn("dbo.Teachers", "LastName", c => c.String(nullable: false));
            AlterColumn("dbo.Teachers", "FirstName", c => c.String(nullable: false));
            AlterColumn("dbo.Teachers", "Mobile", c => c.String(nullable: false));
            AlterColumn("dbo.Students", "CreationTime", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Students", "NationalCode", c => c.String());
            AlterColumn("dbo.Students", "LastName", c => c.String(nullable: false));
            AlterColumn("dbo.Students", "FirstName", c => c.String(nullable: false));
            AlterColumn("dbo.Students", "StudentCode", c => c.String(nullable: false));
        }
    }
}
