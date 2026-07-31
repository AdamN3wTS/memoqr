"use client"
import { UseAuthContext } from "@/context/AuthContext";
import { findEvent, findFullEvent, checkPassword, findFullEventGuest } from "@/lib/event";
import { uploadDone, uploadMedia, uploadURL } from "@/lib/media";
import { EventDto, FullEventDto } from "@/types/event";
import { MediaDto } from "@/types/media";
import { useParams } from "next/navigation"
import { useEffect, useRef, useState } from "react";
import Image from "next/image";
import { FiChevronUp, FiChevronDown, FiImage, FiX, FiGrid, FiLock } from "react-icons/fi";

type PageState = "loading" | "password" | "gallery";

export default function Page(){
    const { slug: id } = useParams();
    const { getValidToken } = UseAuthContext();
    const [event, setEvent] = useState<EventDto|null>(null);
    const [activeIndex, setActiveIndex] = useState(0);
    const [pageState, setPageState] = useState<PageState>("loading");
    const [viewMode, setViewMode] = useState<"grid" | "feed">("grid");
    const containerRef = useRef<HTMLDivElement>(null);
    const itemRefs = useRef<(HTMLDivElement | null)[]>([]);

    const [password, setPassword] = useState("");
    const [passwordError, setPasswordError] = useState<string | null>(null);
    const [isChecking, setIsChecking] = useState(false);
    const [shake, setShake] = useState(false);

    const finder = async () => {
        const res = await findFullEventGuest(id as string);
        if (res.success == false) {
            console.log(res);
            return;
        }
        const event: FullEventDto = res.data as FullEventDto;
        setEvent(event);
        console.log(event);
        setPageState(event.isPassowrd ? "password" : "gallery");
    };
    
    useEffect(() => {
        finder();
    }, []);

    const handlePasswordSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        if (!password || isChecking) return;

        setIsChecking(true);
        setPasswordError(null);

        try {
            const res = await checkPassword(id as string, password);
            if (res?.success) {
                setPageState("gallery");
            } else {
                setPasswordError("Błędne hasło, spróbuj ponownie");
                setShake(true);
                setTimeout(() => setShake(false), 400);
            }
        } catch (err) {
            console.log(err);
            setPasswordError("Coś poszło nie tak, spróbuj ponownie");
        } finally {
            setIsChecking(false);
        }
    };

    const medias: MediaDto[] = ((event as any)?.medias ?? []).filter((m: MediaDto) => m.fileUrl);

    useEffect(() => {
        const container = containerRef.current;
        if (!container || medias.length === 0 || viewMode !== "feed") return;

        const observer = new IntersectionObserver(
            (entries) => {
                entries.forEach((entry) => {
                    if (entry.isIntersecting) {
                        const idx = itemRefs.current.findIndex((el) => el === entry.target);
                        if (idx !== -1) setActiveIndex(idx);
                    }
                });
            },
            { root: container, threshold: 0.6 }
        );

        itemRefs.current.forEach((el) => el && observer.observe(el));
        return () => observer.disconnect();
    }, [medias.length, viewMode]);

    const scrollToIndex = (idx: number) => {
        itemRefs.current[idx]?.scrollIntoView({ behavior: "smooth", block: "start" });
    };

    const openFeed = (idx: number) => {
        setActiveIndex(idx);
        setViewMode("feed");
        requestAnimationFrame(() => {
            itemRefs.current[idx]?.scrollIntoView({ behavior: "auto", block: "start" });
        });
    };

    if (pageState === "loading") {
        return (
            <div className="w-screen h-screen flex flex-col gap-4 items-center justify-center bg-black">
                <div className="relative w-10 h-10">
                    <div className="absolute inset-0 rounded-full border-2 border-white/10" />
                    <div className="absolute inset-0 rounded-full border-2 border-transparent border-t-white animate-spin" />
                </div>
                <span className="text-white/40 text-xs tracking-wide">Ładowanie wydarzenia...</span>
            </div>
        );
    }

    if (pageState === "password") {
        return (
            <div className="w-screen h-screen flex items-center justify-center bg-black px-4">
                <form
                    onSubmit={handlePasswordSubmit}
                    className={`w-full max-w-sm flex flex-col items-center gap-5 bg-white/[0.04] border border-white/10 rounded-2xl px-6 py-8 sm:px-8 sm:py-10 backdrop-blur-sm ${
                        shake ? "animate-[shake_0.4s_ease-in-out]" : ""
                    }`}
                >
                    <div className="w-12 h-12 rounded-full bg-white/10 flex items-center justify-center">
                        <FiLock size={20} className="text-white/80" />
                    </div>

                    <div className="flex flex-col items-center gap-1 text-center">
                        <h1 className="text-white text-base font-medium">Wydarzenie chronione hasłem</h1>
                        <p className="text-white/40 text-sm">Podaj hasło, aby zobaczyć zdjęcia</p>
                    </div>

                    <div className="w-full flex flex-col gap-2">
                        <input
                            type="password"
                            autoFocus
                            value={password}
                            onChange={(e) => {
                                setPassword(e.target.value);
                                if (passwordError) setPasswordError(null);
                            }}
                            placeholder="Hasło"
                            className={`w-full bg-white/5 text-white placeholder:text-white/30 text-sm rounded-xl px-4 py-3 border outline-none transition-colors ${
                                passwordError
                                    ? "border-red-500/50 focus:border-red-500/70"
                                    : "border-white/10 focus:border-white/30"
                            }`}
                        />
                        {passwordError && (
                            <span className="text-red-400 text-xs px-1">{passwordError}</span>
                        )}
                    </div>

                    <button
                        type="submit"
                        disabled={!password || isChecking}
                        className="w-full bg-white text-black text-sm font-medium rounded-xl py-3 transition-opacity disabled:opacity-30 hover:opacity-90"
                    >
                        {isChecking ? "Sprawdzanie..." : "Wejdź"}
                    </button>
                </form>

                <style jsx global>{`
                    @keyframes shake {
                        0%, 100% { transform: translateX(0); }
                        20% { transform: translateX(-6px); }
                        40% { transform: translateX(6px); }
                        60% { transform: translateX(-4px); }
                        80% { transform: translateX(4px); }
                    }
                `}</style>
            </div>
        );
    }

    if (medias.length === 0) {
        return (
            <div className="w-screen h-screen flex flex-col gap-3 justify-center items-center bg-black text-white/60">
                <FiImage size={32} className="opacity-40" />
                <span className="text-sm">Brak zdjęć do wyświetlenia</span>
            </div>
        );
    }

    if (viewMode === "grid") {
        return (
            <div className="w-screen min-h-screen bg-black">
                <div className="sticky top-0 z-10 bg-black/80 backdrop-blur-sm px-4 sm:px-6 py-4 flex items-center justify-between border-b border-white/10">
                    <div className="text-white font-medium text-sm">
                        {medias.length} {medias.length === 1 ? "zdjęcie" : "zdjęć"}
                    </div>
                </div>

                <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-1 sm:gap-2 p-1 sm:p-2">
                    {medias.map((m, i) => (
                        <div
                            key={m.mediaId ?? i}
                            onClick={() => openFeed(i)}
                            className="relative aspect-square cursor-pointer group overflow-hidden bg-white/5 rounded-md sm:rounded-xl"
                        >
                            <Image
                                src={m.fileUrl}
                                alt="event photo"
                                fill
                                sizes="(max-width: 640px) 50vw, (max-width: 1024px) 33vw, 20vw"
                                className="object-cover group-hover:scale-105 transition-transform duration-300"
                            />
                        </div>
                    ))}
                </div>
            </div>
        );
    }

    return (
        <div className="w-screen h-screen bg-black relative overflow-hidden">
            <div
                ref={containerRef}
                className="w-full h-full overflow-y-scroll snap-y snap-mandatory"
                style={{ scrollbarWidth: "none" }}
            >
                {medias.map((m, i) => (
                    <div
                        key={m.mediaId ?? i}
                        ref={(el) => {
                            itemRefs.current[i] = el;
                        }}
                        className="w-full h-full snap-start snap-always flex items-center justify-center relative shrink-0"
                    >
                        <Image
                            src={m.fileUrl}
                            alt="event photo"
                            fill
                            sizes="100vw"
                            className="object-contain sm:object-contain"
                            priority={i === 0}
                        />
                    </div>
                ))}
            </div>

            <button
                onClick={() => setViewMode("grid")}
                className="absolute top-4 left-4 w-10 h-10 rounded-full bg-black/40 hover:bg-black/60 backdrop-blur-sm text-white flex justify-center items-center transition-all"
            >
                <FiX size={20} />
            </button>

            <div className="absolute top-4 left-1/2 -translate-x-1/2 bg-black/40 backdrop-blur-sm text-white text-xs font-medium px-3 py-1.5 rounded-full">
                {activeIndex + 1} / {medias.length}
            </div>

            <div className="hidden sm:flex flex-col gap-1.5 absolute right-4 top-1/2 -translate-y-1/2">
                {medias.map((_, i) => (
                    <button
                        key={i}
                        onClick={() => scrollToIndex(i)}
                        className={`w-1.5 rounded-full transition-all ${
                            i === activeIndex
                                ? "h-4 bg-white"
                                : "h-1.5 bg-white/40 hover:bg-white/60"
                        }`}
                    />
                ))}
            </div>

            <div className="hidden sm:flex flex-col gap-3 absolute right-16 top-1/2 -translate-y-1/2">
                <button
                    onClick={() => scrollToIndex(Math.max(0, activeIndex - 1))}
                    disabled={activeIndex === 0}
                    className="w-11 h-11 rounded-full bg-white/10 hover:bg-white/20 backdrop-blur-sm text-white flex justify-center items-center disabled:opacity-30 transition-all"
                >
                    <FiChevronUp size={20} />
                </button>
                <button
                    onClick={() => scrollToIndex(Math.min(medias.length - 1, activeIndex + 1))}
                    disabled={activeIndex === medias.length - 1}
                    className="w-11 h-11 rounded-full bg-white/10 hover:bg-white/20 backdrop-blur-sm text-white flex justify-center items-center disabled:opacity-30 transition-all"
                >
                    <FiChevronDown size={20} />
                </button>
            </div>

            <style jsx global>{`
                div::-webkit-scrollbar {
                    display: none;
                }
            `}</style>
        </div>
    );
}