import { AuthProvider } from "@/context/AuthContext";
import "./globals.css";
import HeaderPanel from "@/components/HeaderPanel";
import NavPanel from "@/components/NavPanel";
import { GoogleOAuthProvider } from "@react-oauth/google";


export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html
      lang="en"
      className={`h-full antialiased`}
    >
      <body className="min-h-full flex flex-col bg-[rgb(240,238,230)] "><AuthProvider> <HeaderPanel/>{children} </AuthProvider></body>
    </html>
  );
}
