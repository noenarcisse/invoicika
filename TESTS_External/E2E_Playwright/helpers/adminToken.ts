import { readFileSync } from "node:fs";
import { Page } from "@playwright/test";

export async function getTokenFromPage(page: Page) {
    return await page.evaluate(() => localStorage.getItem("token"));
}

export function getToken() {
    const session = JSON.parse(
        readFileSync("playwright/.auth/session_admin.json", "utf-8"),
    );
    const token = session.origins
        .find((o: { origin: string }) => o.origin === "http://localhost:4444")
        ?.localStorage.find((e: { name: string }) => e.name === "token")
        ?.value;

    if (!token) throw new Error("Token is not defined");
    return token;
}
