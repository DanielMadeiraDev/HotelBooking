<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="register.aspx.cs" Inherits="HotelBooking.register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Sign up - HotelBooking</title>
    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="/Public/CSS/global.css" />
</head>
<body class="min-h-screen bg-black bg-[url('/Images/Backgrounds/Sunset.jpg')] bg-cover bg-center flex items-center justify-center p-4 relative overflow-hidden">

    <form id="form1" runat="server" class="w-full flex items-center justify-center">

        <div class="bg-black/20 rounded-2xl shadow-2xl backdrop-blur-2xl w-full max-w-md p-10 py-8 relative z-10">

            <div class="text-center mb-8">
                <h2 class="text-white text-4xl font-bold">HotelBooking</h2>
            </div>

            <div class="space-y-6 px-3">

                <div class="transform transition-all duration-300 focus-within:scale-105">
                    <label for="TB_Name" class="block text-sm font-medium text-white mb-2">Name</label>
                    <asp:TextBox 
                        ID="TB_Name"
                        runat="server"
                        CssClass="w-full px-4 py-3 border text-white placeholder-zinc-300 bg-transparent border-gray-300 outline-none rounded-lg focus:border-white transition-all duration-300"
                        placeholder="John Doe"
                        required="required" />
                </div>

                <div class="transform transition-all duration-300 focus-within:scale-105">
                    <label for="TB_Email" class="block text-sm font-medium text-white mb-2">Email</label>
                    <asp:TextBox 
                        ID="TB_Email"
                        runat="server"
                        TextMode="Email"
                        CssClass="w-full px-4 py-3 border text-white placeholder-zinc-300 bg-transparent border-gray-300 outline-none rounded-lg focus:border-white transition-all duration-300"
                        placeholder="user@example.com"
                        required="required" />
                </div>

                <div class="transform transition-all duration-300 focus-within:scale-105">
                    <label for="TB_Password" class="block text-sm font-medium text-white mb-2">Password</label>
                    <asp:TextBox 
                        ID="TB_Password"
                        runat="server"
                        TextMode="Password"
                        CssClass="w-full px-4 py-3 border text-white placeholder-zinc-300 bg-transparent border-gray-300 outline-none rounded-lg focus:border-white transition-all duration-300"
                        placeholder="••••••••"
                        required="required" />
                </div>

                <!-- Error Message -->
                <asp:Panel ID="PN_Error" runat="server" Visible="false"
                    CssClass="bg-red-500/50 text-white px-4 py-3 rounded-lg text-sm">
                    <asp:Label ID="LB_Error" runat="server" />
                </asp:Panel>

                <asp:Button
                    ID="BT_Register"
                    runat="server"
                    Text="Sign-Up"
                    OnClick="BT_Register_Click"
                    CssClass="w-full bg-white/20 border border-white text-white py-3 rounded-lg font-semibold transition-all duration-300 transform hover:scale-105 hover:shadow-lg hover:cursor-pointer disabled:opacity-20 disabled:cursor-not-allowed" />

            </div>

            <div class="mt-6 pt-6 border-t border-gray-200">
                <p class="text-xs text-white text-center">
                    Already have an account?
                    <a href="login.aspx" class="text-sm underline">
                        Sign-In
                    </a>
                </p>
            </div>

        </div>

    </form>

</body>
</html>
