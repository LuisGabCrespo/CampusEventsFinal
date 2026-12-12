using CampusEvents.Data;using Microsoft.EntityFrameworkCore;using Microsoft.EntityFrameworkCore.Infrastructure;using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace CampusEvents.Migrations;
public partial class EnforceCategoryNameUniqueness:Migration
{
 protected override void Up(MigrationBuilder m){m.AlterColumn<string>(name:"Name",table:"Categories",type:"nvarchar(100)",maxLength:100,nullable:false,collation:"SQL_Latin1_General_CP1_CI_AS",oldClrType:typeof(string),oldType:"nvarchar(max)");m.CreateIndex(name:"IX_Categories_Name",table:"Categories",column:"Name",unique:true);}
 protected override void Down(MigrationBuilder m){m.DropIndex(name:"IX_Categories_Name",table:"Categories");m.AlterColumn<string>(name:"Name",table:"Categories",type:"nvarchar(max)",nullable:false,oldClrType:typeof(string),oldType:"nvarchar(100)",oldMaxLength:100,oldCollation:"SQL_Latin1_General_CP1_CI_AS");}
}
