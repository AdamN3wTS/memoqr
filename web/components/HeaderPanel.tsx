"use client"
import { UseAuthContext } from '@/context/AuthContext';
import { Geist } from 'next/font/google';
import Link from 'next/link';
import { usePathname } from 'next/navigation';
const geistSans = Geist({
  subsets: ['latin'],
  variable: '--font-sans', 
});
export default function HeaderPanel(){
    const {isLoggedIn,loading} = UseAuthContext();
    const pathname = usePathname()
    if(pathname.includes("auth") || pathname.includes("panel") || pathname.includes("buy")||pathname.includes("qr")||pathname.includes("event")){
        return null;
    }
    console.log(isLoggedIn);
    return(<nav className="sticky w-full h-16 bg-[rgb(240,238,230)] top-0 z-50">
        <div className="w-full h-full flex justify-center items-center "> 
            <div className="grid grid-cols-2 w-7xl  h-full">
                <div className={` flex items-center font-semibold  ${geistSans.className}`}>MemoQR
                </div>
                <div className="flex items-center justify-between ">
                    <button className='flex justify-center  items-center cursor-pointer'>Home</button>
                    <button className='flex justify-center  items-center cursor-pointer'>About</button>
                    <button className='flex justify-center  items-center cursor-pointer'>Contact</button>
                    <button className='flex justify-center  items-center cursor-pointer'>Regulamin</button>

                    {isLoggedIn 
                    ? 
                    <Link href="/panel"><button   className="mt-2 bg-[rgb(217,119,87)] px-4 py-2.5 rounded-2xl cursor-pointer
                                text-[rgb(244,241,234)] font-medium
                                hover:bg-[rgb(184,85,47)] transition-all
                                border-2 border-[rgb(232,228,218)]">Panel</button></Link>
                    :
                    <Link href="/auth/register"><button   className="mt-2 bg-[rgb(217,119,87)] px-4 py-2.5 rounded-2xl cursor-pointer
                                text-[rgb(244,241,234)] font-medium
                                hover:bg-[rgb(184,85,47)] transition-all
                                border-2 border-[rgb(232,228,218)]">Zacznij teraz</button></Link>
                    }
                    

                </div>

            </div>
        </div>
    </nav>)
}