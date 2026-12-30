export type User = {
    id: string;
    userName: string;
    description: string;
    hasAddedFirstGame: boolean;
    imageUrl?: string;
    token: string;
    roles: string[];
}