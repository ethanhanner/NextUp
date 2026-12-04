export type User = {
    id: string;
    userName: string;
    displayName: string;
    token: string;
    imageUrl?: string;
    roles: string[];
}

export type LoginRequest = {
    userName: string;
    password: string;
}

export type RegisterRequest = {
    userName: string;
    email: string;
    password: string;
}

