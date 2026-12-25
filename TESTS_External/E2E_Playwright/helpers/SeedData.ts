import { randomUUID as uuidv4 } from "node:crypto";

export function SeedCustomer() {
    const short = uuidv4().slice(0, 8);
    return {
        name: `Smitty Werbenjägermanjansen ${short}`,
        address: "Bikini Bottom",
        email: `smitty_${short}@werberjagermanjansen.com`,
    };
}
