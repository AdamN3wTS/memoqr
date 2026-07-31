import { safeJson } from "./fetchHelper";

const url = process.env.NEXT_PUBLIC_API_URL;
export async function create(){
   if(!url) return null;
    const req = await fetch(`${url}/user-agent/new`,{
        method:'POST',
        headers:{
            "Content-Type": "application/json",
        },  
    })
    return safeJson(req);
}

export async function getUserAgent(token: string, eventId: string) {
    if (!url) return null;

    const encodedToken = encodeURIComponent(token);

    const req = await fetch(`${url}/user-agent/get/${eventId}?token=${encodedToken}`, {
        method: 'GET',
        headers: {
            "Content-Type": "application/json",
        },
    });

    return safeJson(req);
}
