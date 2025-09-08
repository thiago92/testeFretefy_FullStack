import { Component, Input } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { Cidade } from 'src/app/models/regiao.model';

@Component({
  selector: 'app-cidades-modal',
  templateUrl: './cidades-modal.component.html',
  styleUrls: ['./cidades-modal.component.scss']
})
export class CidadesModalComponent {
  @Input() cidades: Cidade[] = [];
  @Input() regiaoNome: string = '';

  constructor(public activeModal: NgbActiveModal) {}

  close(): void {
    this.activeModal.close();
  }
}