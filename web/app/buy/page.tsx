"use client"

import { UseAuthContext } from "@/context/AuthContext";
import getPackages from "@/lib/package";
import { PackageDto } from "@/types/package"
import Link from "next/link";
import { redirect } from "next/navigation";
import { useEffect, useState } from "react"
import { FiCheck, FiPackage } from "react-icons/fi";


export default function Buy(){
    const {isLoggedIn,loading} = UseAuthContext();
    const [packages,setPackages] = useState<PackageDto[]|null>(null);
    const fetcher = async ()=>{
        const res = await getPackages();
        if(res.success==false){
            return;
        }
        const data:PackageDto[]=res.data as PackageDto[];
        setPackages(data);
        return;
    }
    useEffect(()=>{
        if (loading) return; 
        if(!isLoggedIn){
            redirect("/");
        }
        fetcher();
    },[isLoggedIn,loading])
    return(
        <div className="w-screen min-h-screen flex items-center justify-center px-4 py-8">
            <div className="bg-[rgb(244,241,234)] w-full max-w-6xl rounded-4xl overflow-hidden px-6 sm:px-10 py-10 sm:py-14">

                <div className="flex flex-col gap-1 mb-10 text-center">
                    <h1 className="text-2xl sm:text-3xl font-semibold text-[rgb(26,26,24)]">Wybierz pakiet</h1>
                    <p className="text-sm text-[rgb(107,104,99)]">Dopasowany do wielkości Twojej imprezy</p>
                </div>

                <div className="w-full h-full grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-5">
                    {packages == null ? (
                        Array.from({ length: 3 }).map((_, i) => (
                            <div key={i} className="rounded-4xl h-96 bg-white/40 border border-[rgb(232,228,218)] animate-pulse" />
                        ))
                    ) : packages
                        .slice()
                        .sort((a, b) => a.price - b.price)
                        .map((p: PackageDto, i) => {
                            const isPopular = i === 1;
                            return (
                                <div
                                    key={p.packageId}
                                    className={`relative rounded-4xl h-auto sm:h-96 py-8 px-6 flex flex-col justify-between bg-white/60 transition-all hover:-translate-y-1
                                    ${isPopular
                                        ? "border-2 border-[rgb(217,119,87)] shadow-lg"
                                        : "border border-[rgb(232,228,218)] shadow-sm"
                                    }`}
                                >
                                    {isPopular && (
                                        <div className="absolute -top-3 left-1/2 -translate-x-1/2 bg-[rgb(217,119,87)] text-white text-xs font-medium px-3 py-1 rounded-full">
                                            Najpopularniejszy
                                        </div>
                                    )}

                                    <div className="flex flex-col items-center gap-3 text-center">
                                        <div className="w-11 h-11 rounded-xl bg-[rgb(217,119,87)]/10 text-[rgb(217,119,87)] flex justify-center items-center">
                                            <FiPackage size={20} />
                                        </div>
                                        <div className="text-lg font-semibold text-[rgb(26,26,24)]">{p.name}</div>
                                        <div className="text-3xl font-semibold text-[rgb(26,26,24)]">
                                            {p.price} <span className="text-sm font-normal text-[rgb(107,104,99)]">zł</span>
                                        </div>
                                    </div>

                                    <div className="flex flex-col gap-2 my-6">
                                        <div className="flex items-center gap-2 text-sm text-[rgb(107,104,99)]">
                                            <FiCheck className="text-[rgb(217,119,87)] shrink-0" size={16} />
                                            <span>Do {p.limit} zdjęć i wideo</span>
                                        </div>
                                    </div>

                                    <Link href={`/buy/${p.packageId}`}>
                                        <div className={`text-center px-4 py-2.5 rounded-2xl cursor-pointer font-medium transition-all
                                        ${isPopular
                                            ? "bg-[rgb(217,119,87)] text-[rgb(244,241,234)] hover:bg-[rgb(184,85,47)]"
                                            : "bg-[rgb(250,249,246)] border border-[rgb(232,228,218)] text-[rgb(26,26,24)] hover:bg-[rgb(232,228,218)]"
                                        }`}>
                                            Kup teraz
                                        </div>
                                    </Link>
                                </div>
                            );
                        })}
                </div>

            </div>
        </div>
    )
}