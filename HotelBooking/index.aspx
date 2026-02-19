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

    </form>

</body>
</html>
