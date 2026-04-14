<%@ Page Title="" Language="C#" MasterPageFile="~/MainMasterpage.Master" AutoEventWireup="true" CodeBehind="create-hotel.aspx.cs" Inherits="HotelBooking.dashboard.create_hotel" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Create Hotel - HotelBooking</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="max-w-xl mx-auto bg-white/10 backdrop-blur-md border border-white/10 rounded-xl p-8">

    <h1 class="text-2xl font-bold mb-6">Create Hotel</h1>

    <asp:Label ID="LB_Message" runat="server" CssClass="block mb-4 text-green-400"></asp:Label>

    <div class="mb-4">
    <label>Name</label>
    <asp:TextBox ID="TB_Name" runat="server" CssClass="w-full p-3 rounded bg-white/20 border border-white/20 rounded-lg p-3 text-white placeholder-neutral-300 focus:outline-none focus:ring-2 focus:ring-white"/>
    </div>

    <div class="mb-4">
    <label>Manager Id</label>
    <asp:TextBox ID="TB_ManagerId" runat="server" CssClass="w-full p-3 rounded bg-white/20 border border-white/20 rounded-lg p-3 text-white placeholder-neutral-300 focus:outline-none focus:ring-2 focus:ring-white"/>
    </div>

    <div class="mb-4">
    <label>Country</label>
    <asp:TextBox ID="TB_Country" runat="server" CssClass="w-full p-3 rounded bg-white/20 border border-white/20 rounded-lg p-3 text-white placeholder-neutral-300 focus:outline-none focus:ring-2 focus:ring-white"/>
    </div>

    <div class="mb-4">
    <label>Stars (1-5)</label>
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
        <label>Number of Suites</label>
        <asp:TextBox ID="TB_SuiteRooms" runat="server" TextMode="Number"
            CssClass="w-full p-3 rounded bg-white/20 border border-white/20 text-white"/>
    </div>

    <div class="mb-6">
        <label>Suite Price/night (€)</label>
        <asp:TextBox ID="TB_SuitePrice" runat="server" TextMode="Number"
            CssClass="w-full p-3 rounded bg-white/20 border border-white/20 text-white"/>
    </div>

    <div class="mb-6">
    <label>Image (PNG)</label>
    <asp:FileUpload ID="FU_Image" runat="server"
    CssClass="w-full p-2 rounded bg-white/20 border border-white/20 rounded-lg p-3 text-white placeholder-neutral-300 focus:outline-none focus:ring-2 focus:ring-white"/>
    </div>

    <asp:Label ID="LB_Error" runat="server"></asp:Label>

    <asp:Button ID="BT_Create" runat="server" Text="Create Hotel"
    OnClick="BT_Create_Click"
    CssClass="w-full bg-white/30 p-6 mt-6 rounded-xl border border-white/10 hover:scale-105 cursor-pointer transition"/>

    </div>
</asp:Content>
