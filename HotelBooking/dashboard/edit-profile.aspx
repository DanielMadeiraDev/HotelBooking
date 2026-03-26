<%@ Page Title="" Language="C#" MasterPageFile="~/MainMasterpage.Master" AutoEventWireup="true" CodeBehind="edit-profile.aspx.cs" Inherits="HotelBooking.dashboard.edit_profile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Edit Profile - HotelBooking</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="max-w-xl mx-auto bg-white/10 backdrop-blur-md border border-white/10 rounded-xl p-8">

    <h1 class="text-2xl font-bold mb-6">Edit Profile</h1>

    <div class="mb-4">
    <label class="block mb-1 text-sm">Email</label>

    <asp:TextBox ID="TB_Email" runat="server"
    CssClass="w-full p-3 rounded-lg bg-white/20 border border-white/20 rounded-lg p-3 text-white placeholder-neutral-300 focus:outline-none focus:ring-2 focus:ring-white"/>
    </div>

    <div class="mb-4">
    <label class="block mb-1 text-sm">Name</label>

    <asp:TextBox ID="TB_Name" runat="server"
    CssClass="w-full p-3 rounded-lg bg-white/20 border border-white/20 rounded-lg p-3 text-white placeholder-neutral-300 focus:outline-none focus:ring-2 focus:ring-white"/>
    </div>

    <div class="mb-6">
    <label class="block mb-1 text-sm">New Password (Leave blank to keep current)</label>

    <asp:TextBox ID="TB_Password" runat="server" TextMode="Password"
    CssClass="w-full p-3 rounded-lg bg-white/20 border border-white/20 rounded-lg p-3 text-white placeholder-neutral-300 focus:outline-none focus:ring-2 focus:ring-white"/>
    </div>

    <asp:Label ID="LB_Error" runat="server" CssClass="text-red-400 mb-4 block" Visible="false"></asp:Label>

    <asp:Button
    ID="BT_Save"
    runat="server"
    Text="Save Changes"
    OnClick="BT_Save_Click"
    CssClass="w-full mt-4 bg-white/30 p-6 rounded-xl border border-white/10 hover:scale-105 cursor-pointer transition"
    />

    </div>
</asp:Content>
