<%@ Page Title="" Language="C#" MasterPageFile="~/MainMasterpage.Master" AutoEventWireup="true" CodeBehind="hotels.aspx.cs" Inherits="HotelBooking.hotels" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Hotels - HotelBooking</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2 class="text-3xl font-bold mb-8">All Hotels</h2>

    <asp:Repeater ID="RP_Hotels" runat="server">

        <HeaderTemplate>
            <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        </HeaderTemplate>

        <ItemTemplate>

            <div class="bg-white/10 backdrop-blur-md rounded-xl border border-white/10 overflow-hidden hover:scale-105 transition-all duration-300">

            <img src='<%# Eval("imagePath") %>' class="w-full h-48 object-cover" />

            <div class="p-5">

            <h3 class="text-xl font-semibold mb-2">
            <%# Eval("name") %>
            </h3>

            <p class="text-neutral-300 mb-2">
            <%# Eval("country") %>
            </p>

            <p class="text-yellow-400 mb-3">
            <%# new string('★', Convert.ToInt32(Eval("stars"))) %>
            </p>

            <p class="text-neutral-300 mb-4">
                Rating - <%# Convert.ToDecimal(Eval("rating")) == 0 
                    ? "No Ratings Yet" 
                    : String.Format("{0:0.0}", Eval("rating")) %>
            </p>

            <p class="text-sm mb-4">
                From <%# Convert.ToDecimal(Eval("singlePrice")).ToString("F2") %>€ / night
            </p>

            <a href='hotel.aspx?id=<%# Eval("id") %>'
            class="inline-block px-4 py-2 bg-white/20 border border-transparent rounded-lg hover:border-white transition">
            View Hotel
            </a>

            </div>

            </div>

        </ItemTemplate>

    </asp:Repeater>
</asp:Content>
