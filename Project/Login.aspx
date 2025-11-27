<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Project.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
    .auto-style1 {
        width: 117px;
    }
    .auto-style2 {
        width: 117px;
        height: 24px;
    }
    .auto-style3 {
        height: 24px;
    }
    .auto-style4 {
        height: 24px;
        width: 260px;
    }
    .auto-style5 {
        width: 260px;
    }
        .auto-style6 {
            height: 24px;
            width: 547px;
        }
        .auto-style7 {
            width: 547px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <table class="w-100">
    <tr>
        <td class="auto-style2"></td>
        <td class="auto-style4"></td>
        <td class="auto-style6"></td>
        <td class="auto-style3"></td>
    </tr>
    <tr>
        <td class="auto-style2"></td>
        <td class="auto-style4">
            <asp:Label ID="Label3" runat="server" BorderColor="#009933" Text="Username" BackColor="White" ForeColor="#006666"></asp:Label>
        </td>
        <td class="auto-style6">
            <asp:TextBox ID="TextBox1" runat="server" BorderColor="#006666" ForeColor="#006666"></asp:TextBox>
        </td>
        <td class="auto-style3"></td>
        <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>
    </tr>
    <tr>
        <td class="auto-style1">&nbsp;</td>
        <td class="auto-style5">&nbsp;</td>
        <td class="auto-style7">&nbsp;</td>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td class="auto-style1">&nbsp;</td>
        <td class="auto-style5">
            <asp:Label ID="Label4" runat="server" Text="Password" BorderColor="#009933" ForeColor="#006666"></asp:Label>
        </td>
        <td class="auto-style7">
            <asp:TextBox ID="TextBox2" runat="server" BorderColor="#006666" ForeColor="#006666"></asp:TextBox>
        </td>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td class="auto-style1">&nbsp;</td>
        <td class="auto-style5">&nbsp;</td>
        <td class="auto-style7">&nbsp;</td>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td class="auto-style2"></td>
        <td class="auto-style4"></td>
        <td class="auto-style6">
            <asp:Button ID="Button1" runat="server" OnClick="Button2_Click" Text="Login" BackColor="#006666" />
        </td>
        <td class="auto-style3"></td>
    </tr>
    <tr>
        <td class="auto-style1">&nbsp;</td>
        <td class="auto-style5">&nbsp;</td>
        <td class="auto-style7">&nbsp;</td>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td class="auto-style1">&nbsp;</td>
        <td class="auto-style5">&nbsp;</td>
        <td class="auto-style7">
            <asp:Label ID="Label1" runat="server" Text="Label" ForeColor="Red" Visible="False"></asp:Label>
        </td>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td class="auto-style2"></td>
        <td class="auto-style4"></td>
        <td class="auto-style6"></td>
        <td class="auto-style3"></td>
    </tr>
    <tr>
        <td class="auto-style1">&nbsp;</td>
        <td class="auto-style5">
            <asp:Label ID="Label5" runat="server" ForeColor="#006666" Text="Create account"></asp:Label>
        </td>
        <td class="auto-style7">
            <asp:DropDownList ID="DropDownList1" runat="server" BackColor="#006666">
                <asp:ListItem>Admin</asp:ListItem>
                <asp:ListItem>User</asp:ListItem>
            </asp:DropDownList>
            <asp:Button ID="Button2" runat="server" OnClick="Button2_Click1" Text="Register" BackColor="#006666" />
        </td>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td class="auto-style1">&nbsp;</td>
        <td class="auto-style5">&nbsp;</td>
        <td class="auto-style7">&nbsp;</td>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td class="auto-style1">&nbsp;</td>
        <td class="auto-style5">&nbsp;</td>
        <td class="auto-style7">&nbsp;</td>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td class="auto-style1">&nbsp;</td>
        <td class="auto-style5">&nbsp;</td>
        <td class="auto-style7">&nbsp;</td>
        <td>&nbsp;</td>
    </tr>
</table>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
