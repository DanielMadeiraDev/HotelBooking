<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="HotelBooking.index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Hotel Booking</title>
    <script src="https://cdn.tailwindcss.com"></script>
</head>
<body class="bg-gray-100">

    <form id="mainForm" runat="server">

        <nav class="bg-white shadow-md">
            <div class="max-w-7xl mx-auto px-6 py-4 flex justify-between items-center">
                <h1 class="text-2xl font-bold text-indigo-600">Hotel Booking</h1>

                <div class="space-x-6">
                    <asp:HyperLink ID="HL_Home" runat="server" NavigateUrl="index.aspx" CssClass="text-gray-700 hover:text-indigo-600">Home</asp:HyperLink>
                    <asp:HyperLink ID="HL_Hotels" runat="server" NavigateUrl="hotels.aspx" CssClass="text-gray-700 hover:text-indigo-600">Hotels</asp:HyperLink>
                    <asp:HyperLink ID="HL_Login" runat="server" NavigateUrl="login.aspx" CssClass="text-gray-700 hover:text-indigo-600">Login</asp:HyperLink>
                </div>
            </div>
        </nav>

        <section class="bg-indigo-600 text-white py-20">
            <div class="max-w-4xl mx-auto text-center px-6">
                <h2 class="text-4xl md:text-5xl font-bold md-6">Find your perfect stay</h2>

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

        <footer class="bg-gray-800 text-gray-300 py-6 mt-10">
            <div class="max-w-7xl mx-auto px-6 text-center">
                <p>© <%: DateTime.Now.Year %> HotelBooking. All rights reserved.</p>
            </div>
        </footer>

    </form>

</body>
</html>
