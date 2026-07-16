"use client"
import { UseAuthContext } from "@/context/AuthContext";
import { login, register,me as meLib, loginGoogle } from "@/lib/auth";
import Link from "next/link";
import { redirect, useRouter } from "next/navigation";
import { useState } from "react";
import { GoogleLogin, CredentialResponse } from "@react-oauth/google";

export default function Page(){
    const router = useRouter();
    const { loginContext } = UseAuthContext();
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const url = process.env.NEXT_PUBLIC_API_URL;

    const loginHandler = async ()=>{
            if(email!="" && password!=""){
                const apiResponse = await login(email,password)
                if(apiResponse.success!=true){
                    console.log("error")
                    return;
                }
                const me = await meLib(apiResponse.data.token);
                console.log("super :)");
                loginContext(apiResponse.data.token, me.data);
                redirect("/");

            }
         
            
        }
    

  
    return(
        <div className="w-screen min-h-screen flex items-center justify-center px-4 sm:py-8">
            <div className="bg-[rgb(244,241,234)] w-full max-w-md rounded-4xl overflow-hidden px-8 py-10">

                <div className="flex flex-col gap-1 mb-6 text-center">
                    <h1 className="text-2xl font-semibold text-[rgb(26,26,24)]">
                        Zaloguj się
                    </h1>
                    <p className="text-sm text-[rgb(107,104,99)]">
                        Miło Cię znów widzieć
                    </p>
                </div>

                <div className="flex flex-col gap-4">
                    <div className="flex flex-col gap-1.5">
                        <label className="text-sm font-medium text-[rgb(26,26,24)]" htmlFor="email">
                            Email
                        </label>
                        <input
                            value={email}
                            placeholder="twoj@email.com"
                            name="email"
                            id="email"
                            type="email"
                            className="outline-none px-3 py-2 rounded-2xl w-full
                                bg-[rgb(250,249,246)] border border-[rgb(232,228,218)]
                                text-[rgb(26,26,24)] placeholder:text-[rgb(107,104,99)]
                                focus:border-[rgb(217,119,87)] focus:ring-2 focus:ring-[rgb(217,119,87)]/20
                                transition-all"
                            onChange={(e) => setEmail(e.target.value)}
                        />
                    </div>

                    <div className="flex flex-col gap-1.5">
                        <div className="flex items-center justify-between">
                            <label className="text-sm font-medium text-[rgb(26,26,24)]" htmlFor="password">
                                Hasło
                            </label>
                            <Link
                                href="/auth/forgot-password"
                                className="text-xs text-[rgb(217,119,87)] font-medium hover:underline"
                            >
                                Nie pamiętasz hasła?
                            </Link>
                        </div>
                        <input
                            value={password}
                            placeholder="••••••••"
                            name="password"
                            id="password"
                            type="password"
                            className="outline-none px-3 py-2 rounded-2xl w-full
                                bg-[rgb(250,249,246)] border border-[rgb(232,228,218)]
                                text-[rgb(26,26,24)] placeholder:text-[rgb(107,104,99)]
                                focus:border-[rgb(217,119,87)] focus:ring-2 focus:ring-[rgb(217,119,87)]/20
                                transition-all"
                            onChange={(e) => setPassword(e.target.value)}
                        />
                    </div>

                    

                    <button
                    onClick={loginHandler}
                        className="mt-2 bg-[rgb(217,119,87)] px-4 py-2.5 rounded-2xl cursor-pointer
                            text-[rgb(244,241,234)] font-medium
                            hover:bg-[rgb(184,85,47)] transition-all
                            border-2 border-[rgb(232,228,218)]"
                    >
                        Zaloguj się
                    </button>
                </div>

                <div className="flex flex-col gap-4 mt-6">
                    <div className="flex items-center gap-3">
                        <div className="h-px flex-1 bg-[rgb(232,228,218)]" />
                        <span className="text-sm text-[rgb(107,104,99)]">lub kontynuuj przez</span>
                        <div className="h-px flex-1 bg-[rgb(232,228,218)]" />
                    </div>

                    <div className="flex gap-3">
                        
                        <button
                            onClick={loginGoogle}
                            type="button"
                            className="flex-1 flex items-center justify-center gap-2
                                px-4 py-2.5 rounded-2xl cursor-pointer
                                bg-[rgb(250,249,246)] border border-[rgb(232,228,218)]
                                text-[rgb(26,26,24)] font-medium
                                hover:bg-[rgb(232,228,218)] transition-all"
                        >
                            <svg width="18" height="18" viewBox="0 0 18 18">
                                <path fill="#4285F4" d="M17.64 9.2c0-.64-.06-1.25-.16-1.84H9v3.48h4.84a4.14 4.14 0 0 1-1.8 2.72v2.26h2.9c1.7-1.57 2.7-3.88 2.7-6.62z"/>
                                <path fill="#34A853" d="M9 18c2.43 0 4.47-.8 5.96-2.18l-2.9-2.26c-.8.54-1.83.86-3.06.86-2.35 0-4.34-1.59-5.05-3.72H.96v2.33A9 9 0 0 0 9 18z"/>
                                <path fill="#FBBC05" d="M3.95 10.7A5.4 5.4 0 0 1 3.68 9c0-.59.1-1.17.27-1.7V4.97H.96A9 9 0 0 0 0 9c0 1.45.35 2.83.96 4.03l3-2.33z"/>
                                <path fill="#EA4335" d="M9 3.58c1.32 0 2.5.45 3.44 1.35l2.58-2.58C13.46.89 11.43 0 9 0A9 9 0 0 0 .96 4.97l3 2.33C4.66 5.17 6.65 3.58 9 3.58z"/>
                            </svg>
                            
                        </button>

                        <button
                            type="button"
                            className="flex-1 flex items-center justify-center gap-2
                                px-4 py-2.5 rounded-2xl cursor-pointer
                                bg-[rgb(250,249,246)] border border-[rgb(232,228,218)]
                                text-[rgb(26,26,24)] font-medium
                                hover:bg-[rgb(232,228,218)] transition-all"
                        >
                            <svg width="18" height="18" viewBox="0 0 18 18" fill="#1877F2">
                                <path d="M18 9a9 9 0 1 0-10.4 8.9v-6.3H5.3V9h2.3V7c0-2.3 1.36-3.55 3.44-3.55.99 0 2.03.18 2.03.18v2.24h-1.14c-1.13 0-1.48.7-1.48 1.42V9h2.52l-.4 2.6h-2.12v6.3A9 9 0 0 0 18 9z"/>
                            </svg>
                            Facebook
                        </button>
                    </div>

                    <p className="text-center text-sm text-[rgb(107,104,99)]">
                        Nie masz jeszcze konta?{" "}
                        <Link href="/auth/register" className="text-[rgb(217,119,87)] font-medium hover:underline">
                            Załóż konto
                        </Link>
                    </p>
                </div>

            </div>
        </div>
    )
}