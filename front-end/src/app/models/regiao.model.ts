export interface Regiao {
  id: string;
  nome: string;
  ativo: boolean;
  cidades: RegiaoCidade[];
}

export interface RegiaoCidade {
  id: string;
  regiaoId: string;
  cidadeId: string;
  cidadeNome: string; 
  cidadeUF: string;   
  cidade?: Cidade;   
}

export interface Cidade {
  id: string;
  nome: string;
  uf: string;
}

export interface RegiaoCreateDto {
  nome: string;
  cidades: RegiaoCidadeCreateDto[]; 
}

export interface RegiaoCidadeCreateDto {
  cidadeId: string; 
}

export interface RegiaoUpdateDto extends RegiaoCreateDto {
  id: string;
  ativo: boolean;
}