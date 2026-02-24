<%@ Page Title="" Language="C#" MasterPageFile="~/MainMasterpage.Master" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="HotelBooking.index1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="bg-indigo-600 text-white py-20">
        <div class="max-w-4xl mx-auto text-center px-6">
            <h2 class="text-4xl md:text-5xl font-bold mb-6">Find your perfect stay</h2>

            <p class="text-lg mb-10 text-indigo-100">Book hotels at the best prices worldwide</p>

            <div class="bg-white rounded-lg shadow-lg p-6 text-gray-800">
                <div class="grid grid-cols-1 md:grid-cols-4 gap-4">
                    <div class="flex flex-col">
                        <label for="TB_Country" class="mb-1 text-sm font-medium text-gray-600">Country</label>
                        <asp:TextBox ID="TB_Country" runat="server" CssClass="border rounded-lg p-3 w-full focus:ring-2 focus:ring-indigo-500" />
                    </div>

                    <div class="flex flex-col">
                        <label for="TB_CheckIn" class="mb-1 text-sm font-medium text-gray-600">Check-In</label>
                        <asp:TextBox ID="TB_CheckIn" runat="server" TextMode="Date" CssClass="border rounded-lg p-3 w-full focus:ring-2 focus:ring-indigo-500" />
                    </div>

                    <div class="flex flex-col">
                        <label for="TB_CheckIn" class="mb-1 text-sm font-medium text-gray-600">Check-Out</label>
                        <asp:TextBox ID="TB_CheckOut" runat="server" TextMode="Date" CssClass="border rounded-lg p-3 w-full focus:ring-2 focus:ring-indigo-500" />
                    </div>

                    <div class="flex flex-col justify-end">
                        <asp:Button ID="BT_Search" runat="server" Text="Search" CssClass="bg-indigo-600 text-white rounded-lg p-3 hover:bg-indigo-700 transition duration-300" OnClick="BT_Search_Click" />
                    </div>
                </div>
            </div>
        </div>
    </section>

    <section class="max-w-7xl mx-auto px-6 py-16">
        <h3 class="text-3xl font-bold text-gray-800 mb-10 text-center">Featured Hotels</h3>

        <div class="grid grid-cols-1 md:grid-cols-3 gap-8">

            <div class="bg-white rounded-xl shadow-md overflow-hidden hover:shadow-xl transition duration-300">
                <img src="#" class="w-full h-48 object-cover"/>

                <div class="p-6">
                    <h4 class="text-xl font-semibold mb-2">Hotel 1</h4>
                    <p class="text-gray-600 mb-4">A really interesting description of the hotel</p>

                    <asp:Button ID="BT_View1" runat="server" Text="View More" CssClass="bg-indigo-600 text-white px-4 py-2 rounded-lg hover:bg-indigo-700" />
                </div>
            </div>

            <div class="bg-white rounded-xl shadow-md overflow-hidden hover:shadow-xl transition duration-300">
                <img src="#" class="w-full h-48 object-cover"/>

                <div class="p-6">
                    <h4 class="text-xl font-semibold mb-2">Hotel 2</h4>
                    <p class="text-gray-600 mb-4">A really interesting description of the hotel</p>

                    <asp:Button ID="BT_View2" runat="server" Text="View More" CssClass="bg-indigo-600 text-white px-4 py-2 rounded-lg hover:bg-indigo-700" />
                </div>
            </div>

            <div class="bg-white rounded-xl shadow-md overflow-hidden hover:shadow-xl transition duration-300">
                <img src="#" class="w-full h-48 object-cover"/>

                <div class="p-6">
                    <h4 class="text-xl font-semibold mb-2">Hotel 3</h4>
                    <p class="text-gray-600 mb-4">A really interesting description of the hotel</p>

                    <asp:Button ID="BT_View3" runat="server" Text="View More" CssClass="bg-indigo-600 text-white px-4 py-2 rounded-lg hover:bg-indigo-700" />
                </div>
            </div>

        </div>
    </section>
</asp:Content>
