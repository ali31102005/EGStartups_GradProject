export type Creator = {
  id: string;
  name: string;
  avatar: string;
};

export type Product = {
  id: string;
  name: string;
  image: string;
  price: number;
  creator: Creator;
};