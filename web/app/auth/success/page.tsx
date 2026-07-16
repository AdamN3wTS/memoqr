'use client';

import { useEffect } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import { UseAuthContext } from '@/context/AuthContext';
import { me } from '@/lib/auth';

export default function AuthSuccessHandler() {
  const searchParams = useSearchParams();
  const router = useRouter();
    const { loginContext } = UseAuthContext();
    

    const loginHandler = async (token:string)=>{
            
                const meR = await me(token);
                console.log("super :)",meR);
                loginContext(token, meR.data);
                router.replace('/panel');

            }
         
            
        
  useEffect(() => {
    const token = searchParams.get('token');
    console.log(token,'token');
    if (!token) {
      router.replace('/auth/failed');
      return;
    }

    loginHandler(token);

  }, [searchParams, router]);

  return <div>Logowanie...</div>;
}