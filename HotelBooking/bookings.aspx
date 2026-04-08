<%@ Page Title="" Language="C#" MasterPageFile="~/MainMasterpage.Master" AutoEventWireup="true" CodeBehind="bookings.aspx.cs" Inherits="HotelBooking.bookings" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Bookings - HotelBooking</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1 class="text-3xl font-bold mb-8">My Bookings</h1>

    <asp:Repeater ID="RP_Bookings" runat="server">

    <HeaderTemplate>
    <div class="grid md:grid-cols-2 lg:grid-cols-3 gap-6">
    </HeaderTemplate>

    <ItemTemplate>

    <div class="bg-white/10 backdrop-blur-md border border-white/10 rounded-xl overflow-hidden">

    <img src='<%# Eval("imagePath") %>' class="w-full h-40 object-cover"/>

    <div class="p-5">

    <h2 class="text-xl font-semibold mb-2">
    <%# Eval("hotelName") %>
    </h2>

    <p class="text-neutral-300 text-sm mb-1">
    Check-in: <%# Convert.ToDateTime(Eval("checkIn")).ToString("dd MMM yyyy") %>
    </p>

    <p class="text-neutral-300 text-sm mb-1">
    Check-out: <%# Convert.ToDateTime(Eval("checkOut")).ToString("dd MMM yyyy") %>
    </p>

    <p class="mt-4 text-xs text-neutral-300">
        <%# (Convert.ToDateTime(Eval("checkOut")) - Convert.ToDateTime(Eval("checkIn"))).Days %> nights
    </p>

    <p class="text-neutral-300 text-sm mb-3">
        Room: <%# Eval("roomType") %>
    </p>

    <p class="text-green-400 font-semibold">
    € <%# Convert.ToDecimal(Eval("price")).ToString("F2") %>
    </p>

    </div>

    </div>

    </ItemTemplate>

    <FooterTemplate>
    </div>
    </FooterTemplate>

    </asp:Repeater>

</asp:Content>
