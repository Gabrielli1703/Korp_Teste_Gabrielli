import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface ItemNotaFiscal {
  produtoId: number;
  descricaoProduto: string;
  quantidade: number;
}

export interface NotaFiscal {
  id: number;
  numero: number;
  status: string;
  dataCriacao: string;
  itens: ItemNotaFiscal[];
}

export interface AdicionarItemRequest {
  produtoId: number;
  descricaoProduto: string;
  quantidade: number;
}

@Service()
export class NotaFiscalService {
  private http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5193/api/notasfiscais';

  listar(): Observable<NotaFiscal[]> {
    return this.http.get<NotaFiscal[]>(this.baseUrl);
  }

  obterPorId(id: number): Observable<NotaFiscal> {
    return this.http.get<NotaFiscal>(`${this.baseUrl}/${id}`);
  }

  criar(): Observable<NotaFiscal> {
    return this.http.post<NotaFiscal>(this.baseUrl, {});
  }

  adicionarItem(notaId: number, request: AdicionarItemRequest): Observable<NotaFiscal> {
    return this.http.post<NotaFiscal>(`${this.baseUrl}/${notaId}/itens`, request);
  }

  imprimir(notaId: number): Observable<NotaFiscal> {
    return this.http.post<NotaFiscal>(`${this.baseUrl}/${notaId}/imprimir`, {});
  }
}
