package com.cibertec.entity;

import java.time.LocalDateTime;

import jakarta.persistence.*;
import lombok.Data;
import lombok.NoArgsConstructor;

@Entity
@Table(name = "proveedor")
@Data
@NoArgsConstructor
public class ProveedorEntity {

	@Id
    @GeneratedValue(strategy = GenerationType.IDENTITY) 
    @Column(name = "BusinessEntityID")
    private Integer businessEntityID;

    @Column(name = "AccountNumber", length = 15)
    private String accountNumber;

    @Column(name = "Name", length = 50)
    private String name;

    @Column(name = "CreditRating")
    private Byte creditRating;

    @Column(name = "ActiveFlag")
    private Boolean activeFlag;
    
    @Column(name = "ModifiedDate")
    private LocalDateTime modifiedDate;	
}
