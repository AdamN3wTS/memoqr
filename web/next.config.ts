import type { NextConfig } from "next";

const nextConfig:NextConfig = {
  images: {
    remotePatterns: [
      {
        protocol: "https",
        hostname: "pub-f3305ea1ccfd4a74acd856c2877eade8.r2.dev",
      },
    ],
  },
};
export default nextConfig;
