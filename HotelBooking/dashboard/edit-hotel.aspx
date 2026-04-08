<%@ Page Title="" Language="C#" MasterPageFile="~/MainMasterpage.Master" AutoEventWireup="true" CodeBehind="edit-hotel.aspx.cs" Inherits="HotelBooking.dashboard.edit_hotel" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Edit Hotel - HotelBooking</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="max-w-xl mx-auto bg-white/10 backdrop-blur-md border border-white/10 rounded-xl p-8">

    <h1 class="text-2xl font-bold mb-6">Edit Hotel</h1>

    <div class="mb-4">
    <label class="text-sm">Name</label>
    <asp:TextBox ID="TB_Name" runat="server" CssClass="w-full p-3 rounded bg-white/20 border border-white/20 rounded-lg p-3 text-white placeholder-neutral-300 focus:outline-none focus:ring-2 focus:ring-white"/>
    </div>

    <div class="mb-4">
    <label class="text-sm">Manager Id</label>
    <asp:TextBox ID="TB_ManagerId" runat="server" CssClass="w-full p-3 rounded bg-white/20 border border-white/20 rounded-lg p-3 text-white placeholder-neutral-300 focus:outline-none focus:ring-2 focus:ring-white"/>
    </div>

    <div class="mb-4">
    <label class="text-sm">Country</label>
    <asp:TextBox ID="TB_Country" runat="server" CssClass="w-full p-3 rounded bg-white/20 border border-white/20 rounded-lg p-3 text-white placeholder-neutral-300 focus:outline-none focus:ring-2 focus:ring-white"/>
    </div>

    <div class="mb-4">
    <label class="text-sm">Stars (1-5)</label>
    <asp:TextBox ID="TB_Stars" runat="server" TextMode="Number" CssClass="w-full p-3 rounded bg-white/20 border border-white/20 rounded-lg p-3 text-white placeholder-neutral-300 focus:outline-none focus:ring-2 focus:ring-white"/>
    </div>

    <div class="mb-4">
        <label>Number of Single Rooms</label>
        <asp:TextBox ID="TB_SingleRooms" runat="server" TextMode="Number"
            CssClass="w-full p-3 rounded bg-white/20 border border-white/20 text-white"/>
    </div>

    <div class="mb-4">
        <label>Single Price/night (€)</label>
        <asp:TextBox ID="TB_SinglePrice" runat="server" TextMode="Number"
            CssClass="w-full p-3 rounded bg-white/20 border border-white/20 text-white"/>
    </div>

    <div class="mb-4">
        <label>Number of Double Rooms</label>
        <asp:TextBox ID="TB_DoubleRooms" runat="server" TextMode="Number"
            CssClass="w-full p-3 rounded bg-white/20 border border-white/20 text-white"/>
    </div>

    <div class="mb-4">
        <label>Double Price/night (€)</label>
        <asp:TextBox ID="TB_DoublePrice" runat="server" TextMode="Number"
            CssClass="w-full p-3 rounded bg-white/20 border border-white/20 text-white"/>
    </div>

    <div class="mb-4">
        <label>Number of Suite Rooms</label>
        <asp:TextBox ID="TB_SuiteRooms" runat="server" TextMode="Number"
            CssClass="w-full p-3 rounded bg-white/20 border border-white/20 text-white"/>
    </div>

    <div class="mb-4">
        <label>Suite Price/night (€)</label>
        <asp:TextBox ID="TB_SuitePrice" runat="server" TextMode="Number"
            CssClass="w-full p-3 rounded bg-white/20 border border-white/20 text-white"/>
    </div>

    <div class="mb-6">
        <label class="text-sm">Replace Image</label>

        <asp:FileUpload ID="FU_Image" runat="server"
            CssClass="w-full p-2 rounded bg-white/20 border border-white/20 rounded-lg p-3 text-white placeholder-neutral-300 focus:outline-none focus:ring-2 focus:ring-white"/>

        <p class="text-xs text-neutral-200 mt-1">
            Upload .png images (will overwrite current)
        </p>
    </div>

    <asp:Label ID="LB_Message" runat="server" CssClass="block w-full mt-3 px-6 py-3 rounded-lg bg-red-500/20 border border-red-500 text-center"></asp:Label>

    <asp:Button ID="BT_Save" runat="server" Text="Save Changes"
    OnClick="BT_Save_Click"
    CssClass="w-full bg-white/30 p-6 mt-6 rounded-xl border border-white/10 hover:scale-105 cursor-pointer transition"/>

    </div>
</asp:Content>
