-- PostgreSQL Function to calculate total unpaid fines by member
-- This function is called from EF Core

CREATE OR REPLACE FUNCTION get_member_total_fines(p_member_id INT)
RETURNS DECIMAL AS $$
BEGIN
    RETURN COALESCE(
        (
            SELECT COALESCE(SUM(f."Fine1"), 0)
            FROM "Fines" f
            INNER JOIN "Returns" r ON f."ReturnId" = r."Id"
            INNER JOIN "Borrowings" b ON r."BorrowingId" = b."Id"
            WHERE b."MemberId" = p_member_id
        ),
        0
    );
END;
$$ LANGUAGE plpgsql;
