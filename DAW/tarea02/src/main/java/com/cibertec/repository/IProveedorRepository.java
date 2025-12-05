package com.cibertec.repository;

import org.springframework.data.domain.Page;
import org.springframework.data.domain.Pageable;
import org.springframework.data.jpa.repository.JpaRepository;

import com.cibertec.entity.ProveedorEntity;

public interface IProveedorRepository  extends JpaRepository<ProveedorEntity, Integer>{
    
    //Para la paginación
    Page<ProveedorEntity> findAll(Pageable pageable);
}
