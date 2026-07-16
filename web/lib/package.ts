import { safeJson } from "./fetchHelper";

const url = process.env.NEXT_PUBLIC_API_URL;
export default async function getPackages(){
    if(!url) return null;
    const req = await fetch(`${url}/package/packages`,{
        method:'GET',
        headers:{
            "Content-Type": "application/json",
        },
        
    })
    return safeJson(req);

}